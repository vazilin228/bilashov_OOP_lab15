namespace bilashov_OOP_lab15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double a, b, c;

            if (!double.TryParse(tbA.Text, out a) ||
                !double.TryParse(tbB.Text, out b) ||
                !double.TryParse(tbC.Text, out c))
            {
                MessageBox.Show("¬веди нормальн≥ числа");
                return;
            }

            if (a == 0)
            {
                MessageBox.Show("a не може бути 0");
                return;
            }

            double result = (b + Math.Sqrt(b * b + 4 * a * c)) / (2 * a)
                            - Math.Pow(a, 3) * c
                            + Math.Pow(b, -2);

            lblResult.Text = "–езультат: " + result;
        }

        private void btnTime_Click(object sender, EventArgs e)
        {
            int t, n, k, p, q, r;

            if (!int.TryParse(textBox1.Text, out t) ||
                !int.TryParse(textBox2.Text, out n) ||
                !int.TryParse(textBox3.Text, out k) ||
                !int.TryParse(textBox4.Text, out p) ||
                !int.TryParse(textBox5.Text, out q) ||
                !int.TryParse(textBox6.Text, out r))
            {
                MessageBox.Show("¬веди числа нормально");
                return;
            }

            int total = t * 3600 + n * 60 + k;
            total += p * 3600 + q * 60 + r;

            total %= 86400;

            int h = total / 3600;
            int m = (total % 3600) / 60;
            int s = total % 60;

            label4.Text = $"{h:D2}:{m:D2}:{s:D2}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num;

            if (!int.TryParse(tbNum.Text, out num) || num < 1000 || num > 9999)
            {
                MessageBox.Show("4-значне число треба");
                return;
            }

            int first = num / 1000 + (num / 100) % 10;
            int last = (num / 10) % 10 + num % 10;

            lblT3.Text = (first == last) ? "true" : "false";
        }

        private void btnT4_Click(object sender, EventArgs e)
        {
            int day;

            if (!int.TryParse(tbDay.Text, out day) || day < 1 || day > 365)
            {
                MessageBox.Show("1-365 т≥льки");
                return;
            }

            int[] d = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            int m = 0;

            while (day > d[m])
            {
                day -= d[m];
                m++;
            }

            lblT4.Text = $"{day}.{m + 1}";
        }

        private void btnT5_Click(object sender, EventArgs e)
        {
            string s = tbN.Text;

            for (int i = 0; i < s.Length; i++)
            {
                for (int j = i + 1; j < s.Length; j++)
                {
                    if (s[i] == s[j])
                    {
                        lblT5.Text = "false";
                        return;
                    }
                }
            }

            lblT5.Text = "true";
        }

        private void btnT6_Click(object sender, EventArgs e)
        {
            string[] arr = tbArr.Text.Split(' ');

            Array.Reverse(arr);

            lblT6.Text = string.Join(" ", arr);
        }

        private void btnT7_Click(object sender, EventArgs e)
        {
            string text = tbText.Text;

            int count = 0;
            bool inWord = false;

            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c))
                {
                    if (!inWord)
                    {
                        count++;
                        inWord = true;
                    }
                }
                else
                {
                    inWord = false;
                }
            }

            lblT7.Text = count.ToString();
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}
