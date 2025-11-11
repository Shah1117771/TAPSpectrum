using OpenTap;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Display;
using System;
using System.ComponentModel;
using System.Linq;          


namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement
{
    [Display("SA – Mode / Measurement",
        Groups: new[] { "Spectrum Analyzer Control", "SA-Setup" },
        Description: "Create screen , select mode + SA measurement. Click 'Add Settings' to insert the matching settings step.")]


    //[AllowChildrenOfType(typeof(SaSweptSaSettings))]
    //[AllowChildrenOfType(typeof(SaChannelPowerSettings))]
    // [AllowChildrenOfType(typeof(SaObwSettings))]
    //[AllowChildrenOfType(typeof(SaAcpSettings))]

  //[AllowChildrenOfType(typeof(SaHarmonicsSetting)) 

    //[AllowChildrenOfType(typeof(ScreenManager))] 

    public class SaScreenModeMeas : TestStep
    {
        // -------- instrument --------
        [Display("Analyzer", Group: "Instrument", Order: 1)]
        public XSA Analyzer { get; set; }


        // -------- Screen--------
        [Display("Create New Screen", Group: "Screen Setup", Order: 10)]
        public bool CreateNewScreen { get; set; }


        // -------- mode --------
        [Display("Mode", Group: "Select", Order: 20)]
        public XSA.AnalyzerMode Mode { get; set; } = XSA.AnalyzerMode.SpectrumAnalyzer;

        // -------- SA measurement picker (only when SA mode) --------
        [EnabledIf(nameof(Mode), XSA.AnalyzerMode.SpectrumAnalyzer, HideIfDisabled = true)]
        [Display("SA Measurement", Group: "Select", Order: 25)]
        public XSA.SaMeasurement SaMeas { get; set; } = XSA.SaMeasurement.SweptSA;

        // -------- other modes (unchanged; keep if you need them) --------
        [EnabledIf(nameof(Mode), XSA.AnalyzerMode.WLAN, HideIfDisabled = true)]
        [Display("WLAN Measurement", Group: "Select", Order: 27)]
        public XSA.WlanMeasurement WlanMeas { get; set; } = XSA.WlanMeasurement.MonitorSpectrum;

        [EnabledIf(nameof(Mode), XSA.AnalyzerMode.PowerAmplifier, HideIfDisabled = true)]
        [Display("PA Measurement", Group: "Select", Order: 29   )]
        public XSA.PaMeasurement PaMeas { get; set; } = XSA.PaMeasurement.PowerAmplifier;

        [EnabledIf(nameof(Mode), XSA.AnalyzerMode.PhaseNoise, HideIfDisabled = true)]
        [Display("Phase Noise Measurement", Group: "Select", Order: 31)]
        public XSA.PhaseNoiseMeasurement PnMeas { get; set; } = XSA.PhaseNoiseMeasurement.MonitorSpectrum;

        [EnabledIf(nameof(Mode), XSA.AnalyzerMode.EMI, HideIfDisabled = true)]
        [Display("EMI Measurement", Group: "Select", Order: 33)]
        public XSA.EmiMeasurement EmiMeas { get; set; } = XSA.EmiMeasurement.FrequencyScan;

        [EnabledIf(nameof(Mode), XSA.AnalyzerMode.NoiseFigure, HideIfDisabled = true)]
        [Display("NF Measurement", Group: "Select", Order: 35)]
        public XSA.NoiseFigureMeasurement NfMeas { get; set; } = XSA.NoiseFigureMeasurement.NoiseFigure;

        [EnabledIf(nameof(Mode), XSA.AnalyzerMode.Bluetooth, HideIfDisabled = true)]
        [Display("BT Measurement", Group: "Select", Order: 37)] 
        public XSA.BluetoothMeasurement BtMeas { get; set; } = XSA.BluetoothMeasurement.TransmitAnalysis;

    

        [Browsable(false)]
        public bool EnableButton { get; set; } = true;

       
        [Browsable(true)]
        [EnabledIf(nameof(EnableButton), true, HideIfDisabled = true)]
        [Display("➕ Add Measurement Settings",  Group: "Select", Order:  100)]
        [Layout(LayoutMode.FullRow)]


    
        public void AddMeasurementSettings()
        {
            TestStep child = null;

            switch (SaMeas)
            {
                case XSA.SaMeasurement.SweptSA:
                    child = new SaSweptSaSettings();
                    break;

                case XSA.SaMeasurement.ChannelPower:
                    child = new SaChannelPowerSettings();
                    break;

                case XSA.SaMeasurement.OccupiedBW:
                    child = new SaObwSettings();
                    break;

                case XSA.SaMeasurement.AdjacentChannelPower:
                    child = new SaAcpSettings();
                    break;

                case XSA.SaMeasurement.CCDF:
                    child = new SaCCDFSetting();
                    break;
                case XSA.SaMeasurement.Harmonics:
                    child = new SaHarmonicsSetting();
                    break;



            }

            if (child == null) return;

            // Auto-name like ChannelPower_A, OBW_B, etc.
            var countOfSameType = ChildTestSteps.Count(s => s.GetType() == child.GetType());
            var suffix = (char)('A' + countOfSameType);
            child.Name = $"{SaMeas}_{suffix}";

            ChildTestSteps.Add(child);
        }

       
        public override void Run()
        {
            if (Analyzer == null)
                throw new Exception("Select XSA instrument.");

            if (CreateNewScreen)
                Analyzer.CreateScreen();

            // select mode + measurement
            Analyzer.SetMode(Mode);
            if (Mode == XSA.AnalyzerMode.SpectrumAnalyzer)
                Analyzer.SetSaMeasurement(SaMeas);
            else if (Mode == XSA.AnalyzerMode.WLAN)
                Analyzer.SetWlanMeasurement(WlanMeas);
            else if (Mode == XSA.AnalyzerMode.PowerAmplifier)
                Analyzer.SetPaMeasurement(PaMeas);
            else if (Mode == XSA.AnalyzerMode.PhaseNoise)
          

            // pass context to all measurement children
            foreach (var c in ChildTestSteps)
                if (c is ISaChild s) s.SetShared(Analyzer, Mode, SaMeas);

            RunChildSteps();
            UpgradeVerdict(Verdict.Pass);
        }
    }

    // keep your interface here (unchanged)
    public interface ISaChild
    {
        void SetShared(XSA analyzer, XSA.AnalyzerMode mode, XSA.SaMeasurement selectedSaMeas);
    }
}
