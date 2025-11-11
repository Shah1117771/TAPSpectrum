using System;
using System.Globalization;
using OpenTap;

namespace OpenTap.Plugins.XSA
{

    public partial class XSA: ScpiInstrument    
    {


        //======================================================================
        #region MODE / MEASUREMENT SELECT

        public void CreateScreen(string nameOfTab = "")
        {
            if (!string.IsNullOrWhiteSpace(nameOfTab))
                ScpiCommand($":INST:SCR:CRE \"{nameOfTab}\"");
            else
                ScpiCommand(":INST:SCR:CRE");

            ScpiQuery("*OPC?");
        }

        public void SetMode(AnalyzerMode mode)
        {
            ScpiCommand(":INST:SEL {0}", mode);
            ScpiQuery("*OPC?");
        }

        public void SetSaMeasurement(SaMeasurement meas)
        {
            ScpiCommand("CONF:{0}", meas);
            ScpiQuery("*OPC?");
        }

        public void SetWlanMeasurement(WlanMeasurement meas)
        {
            ScpiCommand("CONF:WLAN:{0}", meas);
            ScpiQuery("*OPC?");
        }

        public void SetPaMeasurement(PaMeasurement meas)
        {
            ScpiCommand("CONF:PA:{0}", meas);
            ScpiQuery("*OPC?");
        }

        public void SetPhaseNoiseMeasurement(PhaseNoiseMeasurement meas)
        {
            ScpiCommand("CONF:PNOISE:{0}", meas);
            ScpiQuery("*OPC?");
        }

        public void SetEmiMeasurement(EmiMeasurement meas)
        {
            ScpiCommand("CONF:EMI:{0}", meas);
            ScpiQuery("*OPC?");
        }

        public void SetNoiseFigureMeasurement(NoiseFigureMeasurement meas)
        {
            ScpiCommand("CONF:NF:{0}", meas);
            ScpiQuery("*OPC?");
        }

        public void SetBluetoothMeasurement(BluetoothMeasurement meas)
        {
            ScpiCommand("CONF:BT:{0}", meas);
            ScpiQuery("*OPC?");
        }

        #endregion
        //======================================================================


        //======================================================================
        #region FREQUENCY / SPAN

        public void SetCenterFrequency(double centerHz)
        {
            ScpiCommand(":SENS:FREQ:CENT {0}", centerHz);
            ScpiQuery("*OPC?");
        }

        public void SetSpan(double spanHz)
        {
            ScpiCommand(":SENS:FREQ:SPAN {0}", spanHz);
            ScpiQuery("*OPC?");
        }

        public void SetStartFrequency(double startHz)
        {
            ScpiCommand(":SENS:FREQ:STAR {0}", startHz);
            ScpiQuery("*OPC?");
        }

        public void SetStopFrequency(double stopHz)
        {
            ScpiCommand(":SENS:FREQ:STOP {0}", stopHz);
            ScpiQuery("*OPC?");
        }

     

        public void SetCenterSpan(double centerHz, double spanHz)
        {
            SetCenterFrequency(centerHz);
            SetSpan(spanHz);
           
        }

        public void SetStartStop(double startHz, double stopHz)
        {
            SetStartFrequency(startHz);
            SetStopFrequency(stopHz);
            
        }

        public void SetZeroSpan()
        {
            ScpiCommand(":SENS:FREQ:SPAN 0");
           
        }

        public void SetFullSpan()
        {
            ScpiCommand(":SENS:FREQ:SPAN:FULL");
            
        }

        #endregion
        //======================================================================


        //======================================================================
        #region PROCESSING / DETECTOR

        public void SetRbw(double rbwHz, ResolutionBandwidthMode mode)
        {
            if (mode == ResolutionBandwidthMode.Auto)
                ScpiCommand(":SENS:BAND:RES:AUTO 1");
            else
            {
                ScpiCommand(":SENS:BAND:RES:AUTO 0");
                ScpiCommand(":SENS:BAND:RES {0}", rbwHz);
            }
            ScpiQuery("*OPC?");
        }

        public void SetVbw(double vbwHz, VideoBandwidthMode mode)
        {
            if (mode == VideoBandwidthMode.Auto)
                ScpiCommand(":SENS:BAND:VID:AUTO 1");
            else
            {
                ScpiCommand(":SENS:BAND:VID:AUTO 0");
                ScpiCommand(":SENS:BAND:VID {0}", vbwHz);
            }
            ScpiQuery("*OPC?");
        }

        public void SetDetector(DetectorSimpleMode detector)
        {
            ScpiCommand(":SENS:DET {0}", detector);
            ScpiQuery("*OPC?");
        }

        #endregion
        //======================================================================


        //======================================================================
        #region AMPLITUDE

        public void SetReferenceLevel(double refdBm)
        {
            ScpiCommand(":DISP:WIND:TRAC:Y:SCAL:RLEV {0}", refdBm);
            ScpiQuery("*OPC?");
        }

        public void SetInputAttenuation(double attenDb, bool auto)
        {
            ScpiCommand(":SENS:POW:ATT:AUTO {0}", auto ? 1 : 0);
            if (!auto)
                ScpiCommand(":SENS:POW:ATT {0}", attenDb);
            ScpiQuery("*OPC?");
        }

        #endregion
        //======================================================================


        //======================================================================
        #region MEASUREMENT-SPECIFIC APPLY

        
        public void ApplyChannelPower(double integrationBw, bool avgEnabled = true, int ChpAvgCount = 10)
        {
            // 1. Integration Bandwidth

                ScpiCommand(":SENS:CHP:BAND:INT {0}", integrationBw);

            // 2. Averaging ON/OFF
            ScpiCommand(":SENS:CHP:AVER:STAT {0}", avgEnabled ? 1 : 0);

            // 3. Averaging count (only when enabled)
            if (avgEnabled)
                ScpiCommand(":SENS:CHP:AVER:COUN {0}", ChpAvgCount);

            // 4. Optional wait for completion
            ScpiQuery("*OPC?");
        }


        public void ApplyObw(double percent, string rbwHzOpt)
        {
            ScpiCommand(":SENS:OBW:PERC {0}", percent.ToString("0.###", CultureInfo.InvariantCulture));
            if (!string.IsNullOrWhiteSpace(rbwHzOpt))
                ScpiCommand(":SENS:BAND:RES {0}", rbwHzOpt);
            ScpiQuery("*OPC?");
        }

        public void ApplyAcp(string chanBwHz, string spacingHz, string freqOffsetHz)
        {
            if (!string.IsNullOrWhiteSpace(chanBwHz))
                ScpiCommand(":SENS:ACP:BAND:INT {0}", chanBwHz);
            if (!string.IsNullOrWhiteSpace(spacingHz))
                ScpiCommand(":SENS:ACP:CHAN:SPAC {0}", spacingHz);
            if (!string.IsNullOrWhiteSpace(freqOffsetHz))
                ScpiCommand(":SENS:FREQ:OFFS {0}", freqOffsetHz);
            ScpiQuery("*OPC?");
        }

        public void ApplyCcdf(int sampleCount = 100000)
        {
            ScpiCommand(":SENSe:PSTatistic: COUNts {0}", sampleCount);
        
            ScpiQuery("*OPC?");
        }

        public void ApplyBurstPower(double gateWidth, double gateDelay)
        {
            ScpiCommand(":SENS:BPOW:GATE:WIDT {0}", gateWidth);
            ScpiCommand(":SENS:BPOW:GATE:DEL {0}", gateDelay);
            ScpiQuery("*OPC?");
        }

        public void ApplySpurious(double startHz, double stopHz, double rbw, double vbw)
        {
            ScpiCommand(":SENS:FREQ:STAR {0}", startHz);
            ScpiCommand(":SENS:FREQ:STOP {0}", stopHz);
            ScpiCommand(":SENS:BAND:RES {0}", rbw);
            ScpiCommand(":SENS:BAND:VID {0}", vbw);
            ScpiQuery("*OPC?");
        }

        public void ApplySemMask(string maskName)
        {
            if (!string.IsNullOrWhiteSpace(maskName))
                ScpiCommand($":SENS:SEMask:DEF \"{maskName}\"");
            ScpiQuery("*OPC?");
        }

        public void ApplyToi(double tonePower, double rbw)
        {
            ScpiCommand(":SENS:TOI:POW {0}", tonePower);
            ScpiCommand(":SENS:BAND:RES {0}", rbw);
            ScpiQuery("*OPC?");
        }

        public void ApplyHarmonics(double fundamentalHz, int maxOrder)
        {
            // Set the fundamental frequency (Hz)
            ScpiCommand(":SENS:HARM:FREQ:FUND {0}", fundamentalHz);

            // Set the number of harmonic orders to measure
            ScpiCommand(":SENS:HARM:ORD:COUN {0}", maxOrder);

            // Wait for completion
            ScpiQuery("*OPC?");
        }

        public void ApplyListSweep(string freqListName)
        {
            ScpiCommand($":SENS:LIST:SEL \"{freqListName}\"");
            ScpiQuery("*OPC?");
        }

        public void ApplyPavt(string trigSrc, double timeSpan, double rbw, double vbw)
        {
            ScpiCommand(":TRIG:SOUR {0}", trigSrc);
            ScpiCommand(":SENS:POW:TIME:SPAN {0}", timeSpan);
            ScpiCommand(":SENS:BAND:RES {0}", rbw);
            ScpiCommand(":SENS:BAND:VID {0}", vbw);
            ScpiQuery("*OPC?");
        }

        #endregion
        //======================================================================
    }
}
