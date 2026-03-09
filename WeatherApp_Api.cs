using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WeatherStack
{
    public partial class Main : Form
    {
        string FullName;
        WeatherData weather;

        public Main()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            Color semiTransparentGrey = Color.FromArgb(150, 64, 64, 64);
            panel1.BackColor = semiTransparentGrey;
            panel2.BackColor = semiTransparentGrey;
            panel3.BackColor = semiTransparentGrey;
            panel4.BackColor = semiTransparentGrey;

            FullName = Properties.Settings.Default.FullNAme;

            if (!string.IsNullOrEmpty(FullName))
            {
                await Task.Run(() => load_Data());
                if (weather != null)
                {
                    Set_Data();
                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {
            Color semiTransparentGrey = Color.FromArgb(150, 64, 64, 64);
            panel6.BackColor = semiTransparentGrey;
        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
        {
            FRM_Location fRM_Location = new FRM_Location();
            fRM_Location.Show();
        }

        private void load_Data()
        {
            try
            {
                var url = "http://api.weatherstack.com/current?access_key=7f357ebb4c8402d10e58547a54cd43a3&query=" + FullName;
                HttpHelper httpHelper = new HttpHelper();
                var data = httpHelper.Json_Convert(url);
                weather = Newtonsoft.Json.JsonConvert.DeserializeObject<WeatherData>(data);
            }
            catch { }
        }

        private void Set_Data()
        {
            if (weather != null && weather.current != null)
            {
                lb_city.Text = weather.request.query;
                lb_des.Text = string.Join("", weather.current.weather_descriptions);
                pic_state.ImageLocation = string.Join("", weather.current.weather_icons);
                lb_tep.Text = weather.current.temperature.ToString();
                lb_wind.Text = weather.current.wind_speed.ToString();
                lb_hum.Text = weather.current.humidity.ToString();
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private async void btn_load_Click(object sender, EventArgs e)
        {
            FullName = Properties.Settings.Default.FullNAme;

            if (!string.IsNullOrEmpty(FullName))
            {
                await Task.Run(() => load_Data());
                if (weather != null)
                {
                    Set_Data();
                }
            }
        }
    }
}