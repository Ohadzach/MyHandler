using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

namespace MyHandler
{
    public class HdTimer : Handler
    {
        Context context;
        TextView tv;
        Button btn;
        
        public HdTimer(Context context, TextView tv, Button btn)
        {
            this.context = context;
            this.tv = tv;
            this.btn = btn;
        }
        public override void HandleMessage(Message msg)
        {
            if (msg.Arg1 != -1)
            {
                tv.Text = "" + msg.Arg1;
            }
            else
            {
                
                tv.Text = "END";
                btn.Text = "Start";
                MainActivity.startflag = false;
            }
        }
    }
}