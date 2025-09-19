using Android.App;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using Org.Apache.Http.Client.Params;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace MyHandler
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = true)]
    public class MainActivity : AppCompatActivity, Android.Views.View.IOnClickListener
    {



        Button btnStart, btnAsync;
        EditText timeSet;
        TextView timeShow, fetchTextView;
        HdTimer timerHandler;
        MyTimer myTimer;
        public static bool startflag = false;
        bool pause = false;
        protected override void OnCreate(Bundle savedInstanceState)

        {

            base.OnCreate(savedInstanceState);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.activity_main);
            btnStart = FindViewById<Button>(Resource.Id.btnStart);
            btnAsync = FindViewById<Button>(Resource.Id.btnAsync);
            timeSet = FindViewById<EditText>(Resource.Id.etTime);
            timeShow = FindViewById<TextView>(Resource.Id.etTimeShow);
            fetchTextView = FindViewById<TextView>(Resource.Id.tvFetch);
            btnStart.SetOnClickListener(this);
            btnAsync.SetOnClickListener(this);
            timerHandler = new HdTimer(this, timeShow, btnStart);

            //btnAsync.Click += async (sender, e) =>
            btnAsync.Click += (sender, e) =>
            {
                try
                {
                    fetchTextView.Text = "Fetching";
                    //string result = await FetchDataAsync();
                    string result = FetchDataAsync();
                    fetchTextView.Text = result;
                }
                catch (Exception ex)
                {
                    fetchTextView.Text = $"Error: {ex.Message}";
                }

            };
        }


        public void OnClick(View v)
        {

            if (v == btnStart)
            {
                if (!startflag)
                {
                    try
                    {
                        int timerTime = int.Parse(timeSet.Text);
                        myTimer = new MyTimer(timerHandler, timerTime);
                        btnStart.Text = "Pause";
                        myTimer.Start();
                        startflag = true;
                    }
                    catch (FormatException)
                    {
                        Toast.MakeText(this, "The value have to be numeric in seconds format!", ToastLength.Short).Show();
                        timeSet.Text = "";
                    }
                    catch (Exception ex)
                    {
                        Toast.MakeText(this, ex.Message, ToastLength.Short).Show();
                    }

                }

                else
                {
                    if (!pause) //Set Pause
                    {
                        myTimer.pause = !myTimer.pause;
                        pause = !pause;
                        btnStart.Text = "Continue";
                    }
                    else
                    {
                        myTimer.pause = !myTimer.pause;
                        pause = !pause;
                        btnStart.Text = "Pause";
                    }
                }
            }
            
        }

        //private async Task<String> FetchDataAsync()
        private string FetchDataAsync()
        {
            //using (HttpClient client = new HttpClient())
            //{
            //    await Task.Delay(2000);
            //    var response = await client.GetStringAsync("https://Jsonplaceholder.typicode.com/posts/1");
            //    return response;
            //}
            int counter = 0;
            Task.Delay(1000);
            fetchTextView.Text = "Task Proccess:" + counter++;
            return "End Task";
        }
    }
}