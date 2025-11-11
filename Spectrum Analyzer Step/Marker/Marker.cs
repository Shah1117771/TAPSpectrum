using OpenTap.Plugins.XSA;
using OpenTap;
using System;
using System.ComponentModel;
using System.Linq;

namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Marker
{

    [AllowChildrenOfType(typeof(PeakSearchStep ))]


    [Display("Marker Control",
        Groups: new[] { "Spectrum Analyzer Control", "Marker" },
        Description: "Turn markers on/off, set mode, position, table and couple.")]

    public class MarkerControlStep : TestStep
    {
        [Display("Analyzer", Group: "Connection")]
        public XSA Analyzer { get; set; }

        [Display("Marker # (1–24)", Group: "Marker")]
        public int MarkerIndex { get; set; } = 1;

        [Display("All Markers OFF first", Group: "Marker")]
        public bool AllOffFirst { get; set; }

        [Display("Mode", Group: "Marker")]
        public XSA.MarkerMode Mode { get; set; } = XSA.MarkerMode.POSition;

        [Display("X (Hz)", Group: "Marker")]
        public string X_Hz { get; set; } = "";

        [Display("Y (Ampl)", Group: "Marker")]
        public string Y_Ampl { get; set; } = "";

        [Display("Marker Table ON", Group: "Marker")]
        public bool TableOn { get; set; }

        [Display("Couple ON", Group: "Marker")]
        public bool CoupleOn { get; set; }

        [Display("Marker → Center Freq", Group: "Extras")]
        public bool SetToCenter { get; set; }

        [Display("Marker → Ref Level", Group: "Extras")]
        public bool SetToRefLevel { get; set; }

        [Display("Auto INIT", Group: "Extras")]
        public bool AutoInitiate { get; set; } = true;

        [Browsable(false)]
        public bool EnableButton { get; set; } = true;

        // ---- Buttons ----
        [Browsable(true)]
        [EnabledIf(nameof(EnableButton), true, HideIfDisabled = true)]
        [Display("➕ Peak Search Marker",  Group: "Add Child", Order: 410)]
        [Layout(LayoutMode.FullRow)]
        public void addPeakSearchMarkerChild()
        {
            var child = new PeakSearchStep ();
            var n = ChildTestSteps.Count(ts => ts is MarkerControlStep);
            child.Name = n == 0 ? "Marker" : $"Marker_{(char)('A' + n)}";
            ChildTestSteps.Add(child);
        }



        public override void Run()
        {
            if (Analyzer == null)
                throw new Exception("Select SA Instrument.");

            // ensure SA
            Analyzer.ScpiCommand(":INST:CONF:SA:SANalyzer");
            Analyzer.ScpiQuery("*OPC?");

            if (AllOffFirst)
                Analyzer.MarkerAllOff();

            Analyzer.SetMarkerMode(MarkerIndex, Mode);

            if (!string.IsNullOrWhiteSpace(X_Hz))
                Analyzer.SetMarkerX(MarkerIndex, X_Hz);

            if (!string.IsNullOrWhiteSpace(Y_Ampl))
                Analyzer.SetMarkerY(MarkerIndex, Y_Ampl);

            Analyzer.SetMarkerTable(TableOn);
            Analyzer.SetMarkerCouple(CoupleOn);

            if (SetToCenter)
                Analyzer.MarkerToCenter(MarkerIndex);

            if (SetToRefLevel)
                Analyzer.MarkerToRefLevel(MarkerIndex);

            if (AutoInitiate)
            {
                Analyzer.ScpiCommand(":INIT:IMM");
                Analyzer.ScpiQuery("*OPC?");
            }

            UpgradeVerdict(Verdict.Pass);
        }
    }

}
