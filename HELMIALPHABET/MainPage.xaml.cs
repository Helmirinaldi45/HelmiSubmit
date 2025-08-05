using AppoMobi.Specials;
using GenerativeAI;
using GenerativeAI.Types;
using System.Threading.Tasks;

namespace HELMIALPHABET
{
    public partial class MainPage : ContentPage
    {
        private string MODELAI;
        public MainPage()
        {
            InitializeComponent();
            MODELAI = "gemma-3n-e2b-it";
        }
        private async Task PROSSESORAPLIKASI()
        {
            string input = "";
            GoogleAi CLIENT = new GoogleAi("AIzaSyAwTAFBB-_D9Av_6_FPfUNuLwf2N0Es8V8");
            var genimageai = CLIENT.CreateGenerativeModel(MODELAI);
            var prosses = CLIENT.CreateGeminiModel(MODELAI, new GenerativeAI.Types.GenerationConfig()
            {
                CandidateCount = 1,
                MaxOutputTokens = 1000,
                EnableEnhancedCivicAnswers = true,
                ResponseLogprobs = true,
                RoutingConfig = new GenerativeAI.Types.RoutingConfig()
                {
                    AutoMode = new GenerativeAI.Types.AutoRoutingMode()
                    {
                        ModelRoutingPreference = GenerativeAI.Types.ModelRoutingPreference.PRIORITIZE_QUALITY,
                    },
                    ManualMode = new GenerativeAI.Types.ManualRoutingMode()
                    {
                        ModelName = MODELAI,
                    },
                },
                MediaResolution = GenerativeAI.Types.MediaResolution.MEDIA_RESOLUTION_HIGH,
                TopK = 10,
                TopP = 10,
                Temperature = 1,
                ResponseMimeType = "",
                ResponseModalities = new List<GenerativeAI.Types.Modality>()
                {
                   GenerativeAI.Types.Modality.IMAGE,
                },
                ThinkingConfig = new GenerativeAI.Types.ThinkingConfig()
                {
                    IncludeThoughts = true,
                    ThinkingBudget = 1000,
                },
            });
            var results = genimageai.GenerateContentAsync(new GenerativeAI.Types.GenerateContentRequest()
            {
                GenerationConfig = new GenerativeAI.Types.GenerationConfig()
                {
                    MaxOutputTokens = 100,
                    Temperature = 1,
                    EnableEnhancedCivicAnswers = true,
                    MediaResolution = GenerativeAI.Types.MediaResolution.MEDIA_RESOLUTION_HIGH,
                    ResponseModalities = new List<Modality>()
                    {
                        Modality.TEXT,
                        Modality.IMAGE,
                    },
                },
                Contents = new List<GenerativeAI.Types.Content>()
                {
                    new GenerativeAI.Types.Content()
                    {
                        Parts = new List<GenerativeAI.Types.Part>()
                        {
                            new GenerativeAI.Types.Part()
                            {
                                FileData = new GenerativeAI.Types.FileData()
                                {
                                    FileUri = "",
                                    MimeType = "",
                                },
                            },
                        },
                        Role = "",
                    },
                },
                SystemInstruction = new GenerativeAI.Types.Content()
                {
                    Parts = new List<GenerativeAI.Types.Part>()
                    {
                        new GenerativeAI.Types.Part()
                        {
                            Thought = true,
                        },
                    },
                    Role = Roles.User,
                },
            });
            string result = results.Result.Text;
            switch (result)
            {
                case string A when A.Contains("") && A.StartsWith(""):
                    input += "";
                    break;
                case string B when B.Contains("") && B.StartsWith(""):
                    input += "";
                    break;
                default:
                    input += "";
                    break;
            }
            await TextToSpeech.SpeakAsync("Hi i am Cinta" + input + "I will Help you");
        }
        private async void OLAHDATAMASUK()
        {
            CameraScanner.Maui.CameraView SCAN = new CameraScanner.Maui.CameraView();
            var data = SCAN.CaptureAsync().Result.OpenReadAsync(ScreenshotFormat.Png).Result;
        }
        private async void ALATBANTUPENGGUNAANKOMPUTER()
        {
            Microsoft.Maui.Accessibility.SemanticScreenReader.Default.Announce("");
        }
        private async Task KONTAKDATAPENGGUNAKELUARGA(string trigger)
        {
            if (trigger.Contains(""))
            {
                Microsoft.Maui.ApplicationModel.Communication.ContactPhone contactPhone = new ContactPhone();
                foreach (var item in contactPhone.PhoneNumber)
                {
                    if (item.ToString() == "IBU")
                    {

                    }
                    else if (item.ToString() == "KAKAK")
                    {

                    }
                }
            }
        }
        private async void DETEKTOR()
        {
            //TAMBAHKAN FITUR FULL OTOMASI PERANGKAT
            Microsoft.Maui.Devices.Battery.BatteryInfoChanged += (S, E) =>
            {
                if(E.ChargeLevel < 10)
                {
                    Microsoft.Maui.Devices.Vibration.Vibrate();
                }
                else if(E.ChargeLevel > 10) 
                {
                    Microsoft.Maui.Media.TextToSpeech.SpeakAsync("Hi Charge Your Phone");
                }
            };
            //the future coding job not vibe coding tapi berbasis happy coding,happy coding.
        }
        private async void PENUNJUKJALAN()
        {
            var jalan = await Microsoft.Maui.Devices.Sensors.Geolocation.GetLocationAsync();
            if(jalan.Speed > 1 && jalan.Accuracy > 1 && jalan.VerticalAccuracy > 1)
            {
                Microsoft.Maui.Devices.Sensors.Compass.Default.Start(SensorSpeed.Default);
                Microsoft.Maui.Devices.Sensors.Compass.ReadingChanged += (s, i) =>
                {
                    if(i.Reading.HeadingMagneticNorth > 1)
                    {
                        double aturan = i.Reading.HeadingMagneticNorth;
                    }
                };
            }
        }
        private async Task SPEAK(string input)
        {
        }

        private void CameraView_OnImageCaptured(object sender, CameraScanner.Maui.OnImageCapturedEventArg e)
        {

        }
        private async Task CameraView_Loaded(object sender, EventArgs e)
        {
            Microsoft.Maui.Devices.Sensors.Geolocation.GetLocationAsync();
        }

        private void CameraView_OnDetectionFinished(object sender, CameraScanner.Maui.OnDetectionFinishedEventArg e)
        {

        }
    }
}
