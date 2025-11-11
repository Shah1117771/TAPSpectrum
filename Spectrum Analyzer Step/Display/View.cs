using OpenTap;
using System;
using System.ComponentModel;
using static OpenTap.Plugins.XSA.XSA;

namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep

{
    
    [Display("View Select",
        Groups: new[] { "Spectrum Analyzer Control", "Display" },
        Description: "Selects basic or advanced (user) display view.")]


    public class ViewSelect : TestStep
    {

        public XSA Analyzer { get; set; }

        [Display("Basic View", Group: "View", Order: 10)]
        public BasicView View { get; set; } = BasicView.Normal;

        [Display("Also Select Advanced View", Group: "View", Order: 20)]
        public bool SelectAdvanced { get; set; } = false;

        [EnabledIf(nameof(SelectAdvanced), true, HideIfDisabled = true)]
        [Display("Advanced View Name", Group: "View", Order: 21)]
        public string AdvancedViewName { get; set; } = "Normal 3";

        public override void Run()
        {
            if (Analyzer == null)
                throw new Exception("Select VISA Resource.");

            // ensure instrument is in SA mode if needed
            Analyzer.ScpiCommand(":INST:CONF:SA:SANalyzer");
            Analyzer.ScpiQuery("*OPC?");

            Analyzer.SetBasicView(View);

            if (SelectAdvanced)
                Analyzer.SetAdvancedView(AdvancedViewName);

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
