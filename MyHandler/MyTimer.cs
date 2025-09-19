using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

namespace MyHandler
{
    public class MyTimer
    {
        int counter;
        Handler handler;
        public bool pause { get; set; }
        public MyTimer(Handler handler, int c)
        {
            this.handler = handler;
            this.counter = c;
        }
        public void Start()
        {
            ThreadStart threadStart = new ThreadStart(Run);
            Thread t = new Thread(threadStart);
            this.pause = false;
            t.Start();
        }
        void Run()
        {
            while (counter > 0)
            {
                if (!pause)
                {
                    counter--;
                    Thread.Sleep(1000);
                    Message msg = new Message();
                    msg.Arg1 = counter;
                    handler.SendMessage(msg);
                }
            }
            Message msg1 = new Message();
            msg1.Arg1 = -1;
            handler.SendMessage(msg1);
        }
    }
}