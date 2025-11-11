using OpenTap;
using System;

namespace OpenTap.Plugins.XSA
{
    public partial class XSA


    {
        //======================================================================
        #region ANALYZER MODES
        //======================================================================

        public enum AnalyzerMode
        {
            [Scpi("SA")]
            [Display("Spectrum Analyzer")]
            SpectrumAnalyzer,

            [Scpi("WLAN")]
            [Display("WLAN")]
            WLAN,

            [Scpi("PA")]
            [Display("Power Amplifier")]
            PowerAmplifier,

            [Scpi("PNOISE")]
            [Display("Phase Noise")]
            PhaseNoise,

            [Scpi("EMI")]
            [Display("EMI Receiver")]
            EMI,

            [Scpi("NF")]
            [Display("Noise Figure")]
            NoiseFigure,

            [Scpi("BT")]
            [Display("Bluetooth")]
            Bluetooth
        }

        #endregion
        //======================================================================


        //======================================================================
        #region SPECTRUM ANALYZER MEASUREMENTS
        //======================================================================

        public enum SaMeasurement
        {
            [Scpi("SAN")]
            [Display("Swept SA")]
            SweptSA,

            [Scpi("CHP")]
            [Display("Channel Power")]
            ChannelPower,

            [Scpi("OBW")]
            [Display("Occupied Bandwidth")]
            OccupiedBW,

            [Scpi("ACP")]
            [Display("Adjacent Channel Power")]
            AdjacentChannelPower,

            [Scpi("PST")]
            [Display("CCDF")]
            CCDF,

            [Scpi("HARM")]
            [Display("Harmonics")]
            Harmonics,

        }

        #endregion
        //======================================================================


        //======================================================================
        #region DETECTOR / BANDWIDTH MODES
        //======================================================================

        public enum DetectorSimpleMode
        {
            [Scpi("POS")]
            [Display("Positive Peak")]
            POSitive,

            [Scpi("NEG")]
            [Display("Negative Peak")]
            NEGative,

            [Scpi("SAMP")]
            [Display("Sample")]
            SAMPle,

            [Scpi("NORM")]
            [Display("Normal")]
            NORMal,

            [Scpi("AVER")]
            [Display("Average")]
            AVERage,

            [Scpi("RMS")]
            [Display("RMS")]
            RMS,

            [Scpi("PEAK")]
            [Display("Peak")]
            PEAK
        }

        public enum ResolutionBandwidthMode
        {
            [Scpi("AUTO")]
            [Display("Auto")]
            Auto,

            [Scpi("MAN")]
            [Display("Manual")]
            Manual
        }

        public enum VideoBandwidthMode
        {
            [Scpi("AUTO")]
            [Display("Auto")]
            Auto,

            [Scpi("MAN")]
            [Display("Manual")]
            Manual
        }

        #endregion
        //======================================================================


        //======================================================================
        #region NON-SA MEASUREMENTS (OTHER MODES)
        //======================================================================

        public enum WlanMeasurement
        {
            [Scpi("MONSpectrum")]
            [Display("Monitor Spectrum")]
            MonitorSpectrum,

            [Scpi("PVT")]
            [Display("Power vs Time")]
            PowerVsTime,

            [Scpi("EVM")]
            [Display("EVM")]
            EVM
        }

        public enum PaMeasurement
        {
            [Scpi("PA")]
            [Display("Power Amplifier")]
            PowerAmplifier
        }

        public enum PhaseNoiseMeasurement
        {
            [Scpi("MONSpectrum")]
            [Display("Monitor Spectrum")]
            MonitorSpectrum,

            [Scpi("LOGP")]
            [Display("Log Plot")]
            LogPlot,

            [Scpi("SPOT")]
            [Display("Spot Frequency")]
            SpotFrequency
        }

        public enum EmiMeasurement
        {
            [Scpi("FSC")]
            [Display("Frequency Scan")]
            FrequencyScan,

            [Scpi("STR")]
            [Display("Strip Chart")]
            StripChart,

            [Scpi("APD")]
            [Display("Amplitude Probability Density (APD)")]
            APD
        }

        public enum NoiseFigureMeasurement
        {
            [Scpi("NF")]
            [Display("Noise Figure")]
            NoiseFigure
        }

        public enum BluetoothMeasurement
        {
            [Scpi("TXA")]
            [Display("Transmit Analysis")]
            TransmitAnalysis,

            [Scpi("ACP")]
            [Display("Adjacent Channel Power")]
            AdjacentChannelPower,

            [Scpi("OSB")]
            [Display("Output Spectrum Bandwidth")]
            OutputSpectrumBW
        }

        #endregion
        //======================================================================


        //======================================================================
        #region PRESET / SCREEN / FREQUENCY ACTIONS
        //======================================================================

        public enum PresetAction
        {
            [Scpi("SYST:PRES")]
            [Display("Mode Preset")]
            ModePreset,

            [Scpi("INST:DEF")]
            [Display("App Default")]
            AppDefault,

            [Scpi("SYST:DEF SCR")]
            [Display("Screen Default")]
            ScreenDefault,

            [Scpi("SYST:PRES:FULL")]
            [Display("Full Mode Preset")]
            FullModePreset,

            [Scpi("SYST:DEF MOD")]
            [Display("Restore Default (All Modes)")]
            RestoreDefaultAllMode,

            [Scpi("CONF:SAN")]
            [Display("Measurement Preset")]
            MeasurementPreset,

            [Scpi("SYST:PUP")]
            [Display("Power Up")]
            PowerUp,

            [Scpi("SYST:PUP:PROC")]
            [Display("Restart Application")]
            RestartApp,

            [Scpi("SYST:PDOW NORM")]
            [Display("Shutdown (Normal)")]
            ShutdownNormal,

            [Scpi("SYST:PDOW FORC")]
            [Display("Shutdown (Force)")]
            ShutdownForce,

            [Scpi("SYST:LOFF")]
            [Display("Logoff")]
            Logoff
        }

        public enum ScreenAction
        {
            [Scpi("INST:SCR:CAT?")]
            [Display("List All Screens")]
            ListAllScreens,

            [Scpi("INST:SCR:SEL?")]
            [Display("Show Active Screen")]
            ShowActiveScreen,

            [Scpi("INST:SCR:CRE")]
            [Display("Create Screen")]
            Create,

            [Scpi("INST:SCR:SEL")]
            [Display("Activate by Name")]
            ActivateByName,

            [Scpi("INST:SCR:DEL")]
            [Display("Delete Active Screen")]
            DeleteActive,

            [Scpi("INST:SCR:REN")]
            [Display("Rename Active Screen")]
            RenameActive,

            [Scpi("INST:SCR:DEL:ALL")]
            [Display("Delete All Screens")]
            DeleteAllScreen
        }

        public enum FreqAction
        {
            [Scpi("NONE")]
            [Display("None")]
            None,

            [Scpi("CENTSPAN")]
            [Display("Center/ Span")]
            CenterSpan,

            [Scpi("STARTSTOP")]
            [Display("Start / Stop")]
            StartStop,

            [Scpi("ZEROSP")]
            [Display("Zero Span")]
            ZeroSpan,

            [Scpi("FULLSP")]
            [Display("Full Span")]
            FullSpan,



        }
        public enum Freq
        {
            [Scpi("NONE")]
            [Display("None")]
            None,
            [Scpi("CENTFREQ")]
            [Display("Center Frequency")]
            CenterFreq,

            [Scpi("CENTSPAN")]
            [Display("Span")]
            Span,

        }


        public enum MarkerMode
        {
            [Scpi("POS")]
            [Display("Position")]
            POSition,

            [Scpi("DELT")]
            [Display("Delta")]
            DELTa,

            [Scpi("FIX")]
            [Display("Fixed")]
            FIXed,

            [Scpi("OFF")]
            [Display("Off")]
            OFF
        }

        public enum PeakAction
        {
            [Scpi("MAX")]
            [Display("Max Peak")]
            MaxPeak,

            [Scpi("NEXT")]
            [Display("Next Peak")]
            NextPeak,

            [Scpi("RIGHT")]
            [Display("Right Peak")]
            RightPeak,

            [Scpi("LEFT")]
            [Display("Left Peak")]
            LeftPeak,

            [Scpi("MIN")]
            [Display("Min Peak")]
            MinPeak,

            [Scpi("PTP")]
            [Display("Peak to Peak")]
            PeakToPeak
        }

        public enum TraceType
        {
            [Scpi("WRIT")]
            [Display("Write")]
            WRITe,

            [Scpi("MAXH")]
            [Display("Max Hold")]
            MAXHold,

            [Scpi("MINH")]
            [Display("Min Hold")]
            MINHold,

            [Scpi("AVER")]
            [Display("Average")]
            AVERage
        }

        public enum TriState
        {
            [Display("No Change")]
            NoChange = 0,

            [Display("Off")]
            Off = 1,

            [Display("On")]
            On = 2
        }

        public enum BasicView
        {
            [Scpi("NORM")]
            [Display("Normal")]
            Normal,

            [Scpi("SPEC")]
            [Display("Spectrogram")]
            Spectrogram,

            [Scpi("TZOOM")]
            [Display("Trace Zoom")]
            TraceZoom,

            [Scpi("ZSP")]
            [Display("Zone Span")]
            ZoneSpan
        }

        #endregion
        //======================================================================
        public enum InputImpedance
        {
            [Display("50 Ω")] Ohms50 = 50,
            [Display("75 Ω")] Ohms75 = 75
        }

        public enum PreampBand
        {
            [Display("Low Band")] LOW,
            [Display("Full Range")] FULL
        }

        public enum InputSource
        {
            [Display("RF Input")] RF,
            [Display("External Mixer")] ExternalMixer
        }
    }
}
