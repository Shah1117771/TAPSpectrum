using OpenTap;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Display;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Setup.Input;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Trace;
using System.ComponentModel;
using System.Linq;

namespace OpenTap.Plugins.XSA
{

    [AllowChildrenOfType(typeof(ScreenManager))]
    [AllowChildrenOfType(typeof(TraceControlStep))]

    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement.SaScreenModeMeas))]

    [Display("SA – Swept SA Settings",
        Groups: new[] { "Spectrum Analyzer Control", "SA – Mode / Measurement" },
        Description: "Frequency/span/RBW/VBW/Detector/Amplitude for Swept SA.")]
    public class SaSweptSaSettings : TestStep, ISaChild
    {       

        [Browsable(false)] public XSA Analyzer { get; set; }
        [Browsable(false)] public XSA.AnalyzerMode Mode { get; set; }
        [Browsable(false)] public XSA.SaMeasurement Selected { get; set; }

        [Display("Freq Action", Order: 6)]
        public XSA.FreqAction FreqType { get; set; } = XSA.FreqAction.CenterSpan;
       

        [EnabledIf(nameof(FreqType), XSA.FreqAction.CenterSpan, HideIfDisabled = true)]
        [Display("Center (Hz)", Order: 8)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double CenterHz { get; set; } = 2e9;
        [EnabledIf(nameof(FreqType), XSA.FreqAction.CenterSpan , HideIfDisabled = true)]
        [Display("Span (Hz)", Order: 10)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double SpanHz { get; set; } = 100e6;
        [EnabledIf(nameof(FreqType), XSA.FreqAction.StartStop , HideIfDisabled = true)]
        [Display("Start (Hz)", Order: 12)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double StartHz { get; set; } = 10e6;

        [EnabledIf(nameof(FreqType), XSA.FreqAction.StartStop, HideIfDisabled = true)]
        [Display("Stop (Hz)", Order: 13)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double StopHz { get; set; } = 50e9;

   

        // FILTERING 
         

        [Display("RBW Mode", Group: "filtering", Order: 20)]
        public XSA.ResolutionBandwidthMode RbwMode { get; set; } = XSA.ResolutionBandwidthMode.Auto;

        [Display("RBW (Hz)", Group: "filtering", Order: 21)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double RbwHz { get; set; } = 100e3;

        [Display("VBW Mode", Group: "filtering", Order: 22)]
        public XSA.VideoBandwidthMode VbwMode { get; set; } = XSA.VideoBandwidthMode.Auto;

        [Display("VBW (Hz)", Group: "filtering", Order: 23)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double VbwHz { get; set; } = 100e3;

   

        // amplitude
        [Display("Ref Level (dBm)", Group: "Amplitude", Order: 30)]
       
        [Unit("dBm",UseEngineeringPrefix:true)]
        public double RefLevelDbm { get; set; } = 0;

        [Display("Input Atten (dB)", Group: "Amplitude", Order: 31)]
        [Unit("dB", UseEngineeringPrefix: true)]
        public double InputAttenDb { get; set; } = 10;

        [Display("Input Atten Auto", Group: "Amplitude", Order: 32)]
        public bool InputAttenAuto { get; set; } = true;

        public void SetShared(XSA analyzer, XSA.AnalyzerMode mode, XSA.SaMeasurement selected)
        {
            Analyzer = analyzer;
            Mode = mode;
            Selected = selected;
        }
        [Browsable(false)]
        public bool EnableButton { get; set; } = true;

        [Browsable(true)]
        [EnabledIf(nameof(EnableButton), true, HideIfDisabled = true)]
        [Display("➕ Add Trace " , Group: "Trace", Order:100)]
        [Layout(LayoutMode.FullRow)]
        public void AddTrace()
        {
            // avoid duplicates if you want only one
            var existing = ChildTestSteps.OfType<TraceControlStep>().FirstOrDefault();
            if (existing != null)
            {
                
                Log.Info("A 'Trace' step already exists under this parent.");
                return;
            }

            var child = new TraceControlStep
            {
                Analyzer = this.Analyzer // pre-wire the same instrument
            };

            child.Name = "Trace";
            ChildTestSteps.Add(child);
        }
        [Browsable(false)]
        public bool EnableManageButton { get; set; } = true;

        [Browsable(true)]
        [EnabledIf(nameof(EnableManageButton), true, HideIfDisabled = true)]
        [Display("➕ Manage Screens", Group: "Screen Setup", Order: 1)]
        [Layout(LayoutMode.FullRow)]
        public void AddManageScreen()
        {
            // avoid duplicates if you want only one
            var existing = ChildTestSteps.OfType<ScreenManager>().FirstOrDefault();
            if (existing != null)
            {
                Log.Info("A 'Screen Manager' step already exists under this parent.");
                return;
            }

            var child = new ScreenManager
            {
                Analyzer = this.Analyzer // pre-wire the same instrument
            };

            child.Name = "Screen Manager";
            ChildTestSteps.Add(child);
        }
        [Browsable(false)]
        public bool EnableInputButton { get; set; } = true;

        [Browsable(true)]
        [EnabledIf(nameof(EnableInputButton), true, HideIfDisabled = true)]
        [Display("➕ Input Settings", Group: "Input Setup", Order: 50)]
        [Layout(LayoutMode.FullRow)]
        public void AddInputSettings()
        {
            // prevent duplicates if you only want one
            var existing = ChildTestSteps.OfType<InputSettingsStep>().FirstOrDefault();
            if (existing != null)
            {
                Log.Info("'Input Settings' already added.");
                return;
            }

            var child = new InputSettingsStep
            {
                Analyzer = this.Analyzer
            };

            child.Name = "Input Settings";
            ChildTestSteps.Add(child);
        }




        public override void Run()
        {
            if (Analyzer == null)
                throw new System.Exception("Use this under 'SA – Screen / Mode / Measurement'.");

            // only run if parent actually selected Swept SA
            if (Mode == XSA.AnalyzerMode.SpectrumAnalyzer &&
                Selected == XSA.SaMeasurement.SweptSA)
            {
                // freq
                switch (FreqType)
                {
                    case XSA.FreqAction.CenterSpan:
                        Analyzer.SetSpan( SpanHz);
                        Analyzer.SetCenterFrequency(CenterHz);
                        break;
  
                    case XSA.FreqAction.StartStop:
                        Analyzer.SetStartStop(StartHz, StopHz );
                        break;
                    case XSA.FreqAction.ZeroSpan:
                        Analyzer.SetZeroSpan();
                        break;
                    case XSA.FreqAction.FullSpan:
                        Analyzer.SetFullSpan();
                        break;
                }

                // Filtering / amplitude
                Analyzer.SetRbw(RbwHz, RbwMode);
                Analyzer.SetVbw(VbwHz, VbwMode);
          
                Analyzer.SetReferenceLevel(RefLevelDbm);
                Analyzer.SetInputAttenuation(InputAttenDb, InputAttenAuto);
            }



            RunChildSteps();

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
