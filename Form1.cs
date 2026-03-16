using static System.Net.Mime.MediaTypeNames;

namespace Taschenrechner
{
    public partial class Form1 : Form
    {

        public double? zahl1;
        public double? zahl2;
        public double? ergebnis;
        public string operatoren;
        public List<double?> zahlenarray = new List<double?>();
        public List<string> operatorenarray = new List<string>(); // = { "+", "-", "x", ":" };

        public bool binaerMode = false;
        public static List<Button> buttons = new List<Button>();

        public bool ergebnisberechnet = false;
        public string ergebnisstring;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            buttons.Add(button2);
            buttons.Add(button3);
            buttons.Add(button4);
            buttons.Add(button5);
            buttons.Add(button6);
            buttons.Add(button7);
            buttons.Add(button8);
            buttons.Add(button9);
            buttons.Add(buttonDEC);
            buttons.Add(buttonHEX);
            buttons.Add(buttonKomma);
            buttons.Add(buttonTeilen);
            buttons.Add(buttonMal);
            buttons.Add(buttonQuadrat);
            buttons.Add(buttonWurzel);
            buttons.Add(buttonPlusMinus);

        }

        private void buttonClean_Click(object sender, EventArgs e)
        {
            zahl1 = null;
            zahl2 = null;
            ergebnis = null;
            operatoren = "";
            textBoxErgebnis.Text = "";
            textBoxEingabe.Text = "";
            ergebnisberechnet = true;
            zahlenarray.Clear();
            operatorenarray.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "1";
            }
            else
            {
                textBoxEingabe.Text += "1";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "2";
            }
            else
            {
                textBoxEingabe.Text += "2";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "3";
            }
            else
            {
                textBoxEingabe.Text += "3";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "4";
            }
            else
            {
                textBoxEingabe.Text += "4";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "5";
            }
            else
            {
                textBoxEingabe.Text += "5";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "6";
            }
            else
            {
                textBoxEingabe.Text += "6";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "7";
            }
            else
            {
                textBoxEingabe.Text += "7";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "8";
            }
            else
            {
                textBoxEingabe.Text += "8";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "9";
            }
            else
            {
                textBoxEingabe.Text += "9";
            }
        }
        private void button0_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text == "0")
            {
                textBoxEingabe.Text = "0";

            }
            else
            {

                textBoxEingabe.Text += "0";
            }
        }
        private void buttonPlusMinus_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text.Contains("-"))
            {
                textBoxEingabe.Text = textBoxEingabe.Text.Replace("-", "");
                return;
            }
            else
                textBoxEingabe.Text = "-" + textBoxEingabe.Text;
        }
        private void buttonKomma_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text.Contains(","))
            {
                return;
            }
            else
            {
                textBoxEingabe.Text += ",";
            }
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text != "")
            {
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                zahlenarray.Add(zahl1.Value);
                operatoren = "+";
                operatorenarray.Add("+");
                if (ergebnisberechnet == true)
                {
                    textBoxErgebnis.Text = zahl1.ToString() + operatoren;

                }
                else
                {

                    textBoxErgebnis.Text += zahl1.ToString() + operatoren;
                }
                textBoxEingabe.Text = "";

            }
        }


        private void buttonMal_Click(object sender, EventArgs e)
        {

            if (textBoxEingabe.Text != "")
            {
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                zahlenarray.Add(zahl1.Value);

                operatoren = "x";
                operatorenarray.Add("*");
                if (ergebnisberechnet == true)
                {
                    textBoxErgebnis.Text = zahl1.ToString() + operatoren;
                    ergebnisberechnet = false;
                }
                else
                    textBoxErgebnis.Text += zahl1.ToString() + operatoren;

                textBoxEingabe.Text = "";
            }


        }

        private void buttonTeilen_Click(object sender, EventArgs e)
        {

            if (textBoxEingabe.Text != "")
            {
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                zahlenarray.Add(zahl1.Value);

                operatoren = ":";
                operatorenarray.Add("/");

                if (ergebnisberechnet == true)
                {
                    textBoxErgebnis.Text = zahl1.ToString() + operatoren;
                    ergebnisberechnet = false;
                }
                else
                    textBoxErgebnis.Text += zahl1.ToString() + operatoren;


                textBoxEingabe.Text = "";
            }
        }
        private void buttonMinus_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text != "")
            {
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                zahlenarray.Add(zahl1.Value);

                operatoren = "-";
                operatorenarray.Add(operatoren);


                if (ergebnisberechnet == true)
                {
                    textBoxErgebnis.Text = zahl1.ToString() + operatoren;
                    ergebnisberechnet = false;
                }
                else

                    textBoxErgebnis.Text += zahl1.ToString() + operatoren;

                textBoxEingabe.Text = "";
            }
        }
        private void buttonIst_Click(object sender, EventArgs e)
        {

            ergebnisberechnet = true;
            if (binaerMode)
            {
                //binärmode addieren und subttrahieren
                if (operatoren == "")
                {
                    return;
                }
                zahl2 = Convert.ToDouble(textBoxEingabe.Text);
                zahlenarray.Add(zahl2);
                ergebnis = 0;
                for (int i = 0; i < operatorenarray.Count; i++)
                {
                    if (operatorenarray[i] == "+")
                    //ergebnis += zahlenarray[i + 1];
                    {
                        for (int j = 0; j < zahlenarray.Count; j++)
                        
                            
                        for (int j1 = 0; j1 < zahlenarray[j].ToString().Length; j++)
                        {
                           
                        }
                    }
                    else
                        ergebnis -= zahlenarray[i + 1];
                }
                
              

            }

            else
            {
                if (operatoren == "")
                {
                    return;
                }
                zahl2 = Convert.ToDouble(textBoxEingabe.Text);

                zahlenarray.Add(zahl2.Value);
                for (int i = 0; i < operatorenarray.Count; i++)
                {
                    if (operatorenarray[i] == "*" || operatorenarray[i] == "/")
                    {
                        double? a = zahlenarray[i];
                        double? b = zahlenarray[i + 1];
                        double? ergebnisMalGeteilt;

                        if (operatorenarray[i] == "*")
                            ergebnisMalGeteilt = a * b;
                        else
                            if (b == 0)
                        {
                            textBoxErgebnis.Text = "Fehler: Division durch Null";
                            ergebnisMalGeteilt = null;
                            zahlenarray.Clear();
                            operatorenarray.Clear();
                            zahl1 = null;
                            zahl2 = null;
                            operatoren = "";
                            ergebnis = null;
                            return;
                        }
                        else
                            ergebnisMalGeteilt = a / b;

                        zahlenarray[i] = ergebnisMalGeteilt;
                        zahlenarray.RemoveAt(i + 1);
                        operatorenarray.RemoveAt(i);
                        i--;
                    }
                }
                ergebnis = zahlenarray[0];
                double? ergebnisPlusMinus = zahlenarray[0];

                for (int i = 0; i < operatorenarray.Count; i++)
                {
                    if (operatorenarray[i] == "+")
                        ergebnisPlusMinus += zahlenarray[i + 1];
                    else
                        ergebnisPlusMinus -= zahlenarray[i + 1];
                }
                ergebnis = ergebnisPlusMinus;
            }
                //textBoxEingabe.Text = ergebnis.ToString();
                zahlenarray.Clear();
                operatorenarray.Clear();

                textBoxErgebnis.Text += zahl2.ToString() + "=" + ergebnis;
                textBoxEingabe.Text = ergebnis.ToString();
                zahl1 = null;
                zahl2 = null;
                operatoren = "";
            
        }
        private void buttonZurueck_Click(object sender, EventArgs e)
        {
            //soll letzte symbol in der eingabe löschen
            if (textBoxEingabe.Text.Length != 0)
            {
                textBoxEingabe.Text = textBoxEingabe.Text.Remove(textBoxEingabe.Text.Length - 1);
            }
        }

        private void buttonQuadrat_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text != "")
            {
                ergebnisberechnet = true;
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                ergebnis = zahl1 * zahl1;
                textBoxErgebnis.Text = "sqr(" + zahl1.ToString() + ")=" + ergebnis.ToString();
                textBoxEingabe.Text = ergebnis.ToString();
                zahl1 = null;
                operatoren = "";
            }
        }

        private void buttonWurzel_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text != "")
            {
                ergebnisberechnet = true;
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                if (zahl1 < 0)
                {
                    textBoxErgebnis.Text = "Fehler: Negative Zahl unter der Wurzel";
                    return;
                }
                ergebnis = Math.Sqrt(zahl1.Value);
                textBoxErgebnis.Text = "Wurzel(" + zahl1.ToString() + ")=" + ergebnis.ToString();
                textBoxEingabe.Text = ergebnis.ToString();
                zahl1 = null;
                operatoren = "";
            }
        }

        private void buttonHEX_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text != "")
            {
                ergebnisberechnet = true;
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                int zahl = Convert.ToInt32(zahl1.Value);
                string hex = "";
                if (zahl1 < 0)
                {
                    textBoxErgebnis.Text = "Fehler: Zahl muss positiv sein";
                    return;
                }
                if (textBoxEingabe.Text.Contains(","))
                {
                    textBoxErgebnis.Text = "Fehler: Keine Zahlen mit Komma";
                    return;
                }
                while (zahl > 0)
                {
                    int rest = zahl % 16;
                    if (rest < 10)
                        hex = rest.ToString() + hex;
                    else
                        hex = ((char)(rest - 10 + 'A')).ToString() + hex;
                    zahl /= 16;
                }
                textBoxErgebnis.Text = "Hexadezimal: " + hex;
            }
        }

        private void buttonDEC_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text != "")
            {
                ergebnisberechnet = true;
                ergebnis = 0.0;
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                string zahl = textBoxEingabe.Text;


                int[] zahlInArray = new int[zahl.Length];

                for (int i = 0; i < zahl.Length; i++)
                {
                    zahlInArray[i] = Convert.ToInt32(zahl[i].ToString());
                }

                int zaehler = 1;
                int exp = 0;
                if (zahl1 < 0)
                {
                    textBoxErgebnis.Text = "Fehler: Zahl muss positiv sein";
                    return;
                }
                if (textBoxEingabe.Text.Contains(","))
                {
                    textBoxErgebnis.Text = "Fehler: Keine Zahlen mit Komma";
                    return;
                }
                if (textBoxEingabe.Text.Any(c => c != '0' && c != '1'))
                {
                    textBoxErgebnis.Text = "Fehler: Nur 0 und 1 erlaubt";
                    return;
                }
                else
                    for (int i = textBoxEingabe.Text.Length - 1; i >= 0; i--)
                    {
                        zaehler = (int)Math.Pow(2, exp);

                        ergebnis += zahlInArray[i] * zaehler;

                        exp++;
                    }
                textBoxErgebnis.Text = "Dezimal: " + ergebnis.ToString();
            }
            zahl1 = null;
            operatoren = "";
        }

        private void buttonBinaer_Click(object sender, EventArgs e)
        {
            if (textBoxEingabe.Text != "")
            {
                ergebnisberechnet = true;
                zahl1 = Convert.ToDouble(textBoxEingabe.Text);
                int zahl = Convert.ToInt32(zahl1.Value);
                string binaer = "";
                if (zahl1 < 0)
                {
                    textBoxErgebnis.Text = "Fehler: Zahl muss positiv sein";
                    return;
                }
                if (textBoxEingabe.Text.Contains(","))
                {
                    textBoxErgebnis.Text = "Fehler: Keine Zahlen mit Komma";
                    return;
                }
                while (zahl > 0)
                {
                    int rest = zahl % 2;
                    binaer = rest.ToString() + binaer;
                    zahl /= 2;
                }
                textBoxErgebnis.Text = "Binär: " + binaer;
            }
        }


        private void checkBoxBinaerMode_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxBinaermode.Checked)
            {
                binaerMode = true;
                foreach (var button in buttons)
                {
                    button.Enabled = false;
                }
            }
            else
            {
                binaerMode = false;
                foreach (var button in buttons)
                {
                    button.Enabled = true;
                }
            }

        }
    }
}
