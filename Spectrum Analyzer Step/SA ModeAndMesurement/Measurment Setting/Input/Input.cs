using OpenTap;
using System;
using static OpenTap.Plugins.XSA.XSA;

namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Setup.Input
{

    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SaSweptSaSettings))]

    [Display("Input Settings",
        Groups: new[] { "Spectrum Analyzer Control", "Setup", "Input" },
        Description: "Set input source, impedance (50/75 Ω), and internal preamp (enable + band).")]
    public class InputSettingsStep : TestStep
    {
        public XSA Analyzer { get; set; }
        // ---- Input Source ----
        [Display("Source", Group: "Input Source", Order: 10)]
        public InputSource Source { get; set; } = InputSource.RF;

        // ---- Impedance ----
        [Display("Impedance", Group: "Impedance", Order: 20)]
        public InputImpedance Impedance { get; set; } = InputImpedance.Ohms50;

        // ---- Preamp ----
        [Display("Enable", Group: "Preamp", Order: 30)]
        public bool PreampEnable { get; set; } = false;

        [EnabledIf(nameof(PreampEnable), true, HideIfDisabled = true)]
        [Display("Band", Group: "Preamp", Order: 31)]
        public PreampBand PreampBand { get; set; } = PreampBand.LOW;

        public override void Run()
        {
            if (Analyzer == null)
                throw new Exception("Select analyzer.");

            // Apply in a simple, predictable order
            Analyzer.SetInputSource(Source);
            Analyzer.SetInputImpedance(Impedance);
            Analyzer.SetPreamp(PreampEnable, PreampBand);

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
