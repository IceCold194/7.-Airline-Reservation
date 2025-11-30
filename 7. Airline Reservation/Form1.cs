using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _7.Airline_Reservation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Flight myFlight = new PassengerFlight(textBoxFlightNo.Text, Convert.ToInt32(numericUpDownPassengers.Text));

            MessageBox.Show(myFlight.ShowDetails(), "Flight Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
