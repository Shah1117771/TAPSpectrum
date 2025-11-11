using OpenTap.Plugins.XSA;

using OpenTap;
using System;

namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Marker
{

    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Marker.MarkerControlStep))]
    [Display("Peak Search",
        Groups: new[] { "Spectrum Analyzer Control", "Marker" },
        Description: "Do Max / Next / Left / Right / Min / Pk-Pk on selected marker.")]
    [AllowAsChildIn(typeof(MarkerControlStep))]   // ← this is the link
    public class PeakSearchStep : TestStep
    {
        [Display("Action", Group: "Peak")]
        public XSA.PeakAction Action { get; set; } = XSA.PeakAction.MaxPeak;

        [Display("Auto INIT", Group: "Peak")]
        public bool AutoInitiate { get; set; } = true;

        public override void Run()
        {
            // get the parent
            var parent = GetParent<MarkerControlStep>();
            if (parent == null)
                throw new Exception("Add this step as a child of Marker Control.");

            var analyzer = parent.Analyzer;
            var markerIndex = parent.MarkerIndex;

            analyzer.ScpiCommand(":INST:CONF:SA:SANalyzer");
            analyzer.ScpiQuery("*OPC?");

            analyzer.DoPeakOperation(markerIndex, Action);

            if (AutoInitiate)
            {
                analyzer.ScpiCommand(":INIT:IMM");
                analyzer.ScpiQuery("*OPC?");
            }

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
