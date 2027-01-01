using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace BssOverlay;

/// <summary>Den "goofy ahh DVD": når en valgt flise har styrke ved at løbe ud, vises dens ikon et tilfældigt sted på skærmen og hopper rundt som et DVD-logo. Flere kan hoppe på én gang; når en flise fornyes eller går ud, forsvinder dens hopper.</summary>
public sealed class DvdWindow
{
    private readonly Dictionary<string, Hopper> _hoppers = new();

    /// <summary>Alle vinduer der lige er på skærmen, så overlayet kan lægge dem øverst og regne med dem.</summary>
    public IEnumerable<FloatingWindow> Live => _hoppers.Values.Where(h => h.IsVisible);

    /// <summary>Hver tick: er en valgt, tidsatt flise lige gået ind i "ved at slutte"-feltet, vises dens ikon og får lov til at hoppe. Er den ikke længere inden for feltet (fornyet eller gået ud), gemmes hopperen.</summary>
    public void Update(Snapshot snap, Settings settings)
    {
        foreach (var b in Catalog.BuffsFor(settings.Hive))
        {
            if (settings.Hidden.Contains(b.Id)) continue;
            var s = snap[b];
            bool ending = s.Active && s.Timed && s.Seconds <= settings.VoiceSeconds;
            if (ending) Hop(b.Id, settings);
            // Kun når flisen er frisk igen (fornyet eller hentet på ny), ikke da den bare er gået ud.
            else if (s.Active && _hoppers.TryGetValue(b.Id, out var old) && old.IsVisible) { old.Stop(); old.Hide(); }
        }
    }

    /// <summary>Slår man toggleren fra: stop alle og gem sig.</summary>
    public void Park() { foreach (var h in _hoppers.Values) { h.Stop(); if (h.IsVisible) h.Hide(); } }

    /// <summary>Gennemsigtigheden (0-100) til de hoptere der allerede er i gang.</summary>
    public void Opacity(double percent) { foreach (var h in _hoppers.Values) h.Opacity = percent / 100; }

    private void Hop(string id, Settings settings)
    {
        if (!_hoppers.TryGetValue(id, out var h)) { h = new Hopper(id) { Opacity = settings.DvdOpacity / 100 }; _hoppers[id] = h; }
        h.Size = 66 * settings.DvdSize / 100; // flisens ikon er 66 px
        // Kun hvis den ikke allerede hopper: ellers ville hver tick sætte den på en ny tilfældig plads.
        if (!h.IsVisible) h.Launch();
    }

    /// <summary>Én hopper: ikon, tilfældig plads og faret, der studsager mod kantens.</summary>
    private sealed class Hopper : FloatingWindow
    {
        private readonly Border _icon = new() { Width = 99, Height = 99, CornerRadius = new CornerRadius(9) };

        /// <summary>Brede og højde i pixels; sættes af menuens skyder.</summary>
        public double Size { get => _icon.Width; set { _icon.Width = _icon.Height = value; } }
        private readonly DispatcherTimer _move = new() { Interval = TimeSpan.FromMilliseconds(33) };
        private double _x, _y, _vx, _vy;

        public Hopper(string id)
        {
            Title = "QEPollo DVD";
            Body = _icon;
            _icon.Background = Tile.IconBrush(id);
            _move.Tick += (_, _) => Step();
        }

        public void Launch()
        {
            var rnd = Random.Shared;
            // Shortcut: kun primærskærmen som bane, flere skærme er ikke medregnet.
            _x = rnd.NextDouble() * (SystemParameters.PrimaryScreenWidth - Size);
            _y = rnd.NextDouble() * (SystemParameters.PrimaryScreenHeight - Size);
            double angle = rnd.NextDouble() * Math.PI * 2;
            _vx = Math.Cos(angle) * 260; _vy = Math.Sin(angle) * 260;
            Left = _x; Top = _y;
            if (!IsVisible) Show();
            _move.Start();
        }

        public void Stop() => _move.Stop();

        private void Step()
        {
            _x += _vx * 0.033; _y += _vy * 0.033;
            double w = SystemParameters.PrimaryScreenWidth - Size, h = SystemParameters.PrimaryScreenHeight - Size;
            if (_x < 0) { _x = 0; _vx = Math.Abs(_vx); } else if (_x > w) { _x = w; _vx = -Math.Abs(_vx); }
            if (_y < 0) { _y = 0; _vy = Math.Abs(_vy); } else if (_y > h) { _y = h; _vy = -Math.Abs(_vy); }
            Left = _x; Top = _y;
        }
    }
}