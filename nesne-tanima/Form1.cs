using Emgu.CV;
using Emgu.CV.Dnn;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Speech.Synthesis;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace nesne_tanima
{
    public partial class Form1 : Form
    {
        private VideoCapture _capture;
        private Mat _frame;
        private Net _net;
        private string[] _classNames;
        private bool _isRunning = false;
        private Task _cameraTask;
        private SpeechSynthesizer _synth;
        private string _lastSpokenObject = "";

        private VectorOfMat _outputs = new VectorOfMat();
        private string[] _outputLayerNames;

        private const int YoloInputSize = 416;

        private const float ConfidenceThreshold = 0.5f;
        private const float NmsThreshold = 0.4f;

        public Form1()
        {
            InitializeComponent();
            LoadModel();
        }

        private void LoadModel()
        {
            try
            {
                string tamYol = @"D:\Yeni klasör\nesne-tanima\nesne-tanima\Yolo\";
                string cfgDosyasi = tamYol + "yolov4.cfg";
                string weightsDosyasi = tamYol + "yolov4.weights";
                string namesDosyasi = tamYol + "coco.names";

                _net = DnnInvoke.ReadNetFromDarknet(cfgDosyasi, weightsDosyasi);
                _net.SetPreferableBackend(Emgu.CV.Dnn.Backend.OpenCV);
                _net.SetPreferableTarget(Emgu.CV.Dnn.Target.Cpu);

                _classNames = File.ReadAllLines(namesDosyasi);

                _outputLayerNames = _net.UnconnectedOutLayersNames;

                _synth = new SpeechSynthesizer();
                _synth.SetOutputToDefaultAudioDevice();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model yüklenirken bir hata oluþtu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnBaslatDurdur.Enabled = false;
            }
        }

        private void btnBaslatDurdur_Click(object sender, EventArgs e)
        {
            if (!_isRunning)
            {
                try
                {
                    _capture = new VideoCapture(0);
                    if (!_capture.IsOpened)
                    {
                        MessageBox.Show("Kamera açýlamadý!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _frame = new Mat();
                    _isRunning = true;
                    btnBaslatDurdur.Text = "Durdur";

                    _cameraTask = Task.Run(() => ProcessCamera());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kamera baþlatýlýrken hata: " + ex.Message);
                }
            }
            else
            {
                _isRunning = false;
                _cameraTask?.Wait();
                _capture?.Release();
                _frame?.Dispose();
                btnBaslatDurdur.Text = "Baþlat";
                pbKamera.Image = null;
                _lastSpokenObject = "";
            }
        }

        private void ProcessCamera()
        {
            while (_isRunning)
            {
                _capture.Read(_frame);
                if (_frame.IsEmpty)
                    break;

                Mat blob = DnnInvoke.BlobFromImage(_frame, 1.0 / 255.0, new Size(YoloInputSize, YoloInputSize), new MCvScalar(0, 0, 0), true, false);

                _net.SetInput(blob);

                _net.Forward(_outputs, _outputLayerNames);

                DetectObjects(_frame, _outputs);

                try
                {
                    Bitmap bitmap = _frame.ToBitmap();
                    pbKamera.Invoke(new Action(() =>
                    {
                        pbKamera.Image = bitmap;
                    }));
                }
                catch (Exception)
                {
                }

                blob.Dispose();
                _outputs.Clear();
            }
        }

        private void DetectObjects(Mat frame, VectorOfMat outputBlobs)
        {
            var boxes = new List<Rectangle>();
            var confidences = new List<float>();
            var classIds = new List<int>();

            for (int k = 0; k < outputBlobs.Size; k++)
            {
                var blob = outputBlobs[k];
                var data = (float[,])blob.GetData();

                for (int i = 0; i < data.GetLength(0); i++)
                {
                    float[] scores = new float[_classNames.Length];
                    for (int j = 0; j < _classNames.Length; j++)
                    {
                        scores[j] = data[i, j + 5];
                    }

                    var (bestScore, bestIndex) = GetBestClass(scores);
                    var confidence = data[i, 4] * bestScore;

                    if (confidence > ConfidenceThreshold)
                    {
                        float cx = data[i, 0] * frame.Width;
                        float cy = data[i, 1] * frame.Height;
                        float w = data[i, 2] * frame.Width;
                        float h = data[i, 3] * frame.Height;

                        int x = (int)(cx - w / 2);
                        int y = (int)(cy - h / 2);

                        boxes.Add(new Rectangle(x, y, (int)w, (int)h));
                        confidences.Add(confidence);
                        classIds.Add(bestIndex);
                    }
                }
            }

            int[] indices = DnnInvoke.NMSBoxes(boxes.ToArray(), confidences.ToArray(), ConfidenceThreshold, NmsThreshold);

            foreach (int i in indices)
            {
                Rectangle box = boxes[i];
                int classId = classIds[i];
                string label = _classNames[classId];

                CvInvoke.Rectangle(frame, box, new MCvScalar(0, 255, 0), 2);
                CvInvoke.PutText(frame, $"{label} ({confidences[i]:P0})", new Point(box.X, box.Y - 10), Emgu.CV.CvEnum.FontFace.HersheySimplex, 0.6, new MCvScalar(0, 0, 255), 2);

                if (label != _lastSpokenObject && _synth.State == SynthesizerState.Ready)
                {
                    _lastSpokenObject = label;
                    _synth.SpeakAsync(label);
                }
            }
        }

        private (float score, int index) GetBestClass(float[] scores)
        {
            float bestScore = 0;
            int bestIndex = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] > bestScore)
                {
                    bestScore = scores[i];
                    bestIndex = i;
                }
            }
            return (bestScore, bestIndex);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isRunning = false;
            _cameraTask?.Wait();
            _capture?.Release();
            _net?.Dispose();
            _frame?.Dispose();
            _synth?.Dispose();
        }
    }
}