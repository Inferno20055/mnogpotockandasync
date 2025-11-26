using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace mnogpotockandasync
{
    public partial class Form1 : Form
    {
        private ManualResetEvent primePauseEvent = new ManualResetEvent(true);
        private ManualResetEvent fibonacciPauseEvent = new ManualResetEvent(true);
        private Thread generationThread;
        private Thread primeThread;
        private Thread fibonacciThread;
        public Form1()
        {
            InitializeComponent();
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            if (generationThread != null && generationThread.IsAlive)
            {
                MessageBox.Show("Генерация уже запущена!");
                return;
            }

            resultbox.Clear();

            int lowerBound = 2; 
            if (!string.IsNullOrWhiteSpace(duwnlimit.Text))
            {
                if (int.TryParse(duwnlimit.Text, out int parsedLower) && parsedLower >= 2)
                {
                    lowerBound = parsedLower;
                }
                else
                {
                    MessageBox.Show("Некорректное значение нижнего предела. Используем 2.");
                }
            }

            int? upperBound = null;
            if (!string.IsNullOrWhiteSpace(uplimit.Text))
            {
                if (int.TryParse(uplimit.Text, out int parsedUpper))
                {
                    if (parsedUpper >= lowerBound)
                    {
                        upperBound = parsedUpper;
                    }
                    else
                    {
                        MessageBox.Show("Верхний предел должен быть больше или равен нижнему. Игнорируем верхний предел.");
                        upperBound = null; 
                    }
                }
                else
                {
                    MessageBox.Show("Некорректное значение верхнего предела. Будет генерировать до завершения.");
                    upperBound = null;
                }
            }

            generationThread = new Thread(() => GeneratePrimes(lowerBound, upperBound));
            generationThread.IsBackground = true;
            generationThread.Start();
        }

        private void GeneratePrimes(int start, int? end)
        {
            int current = start;

            while (true)
            {
                primePauseEvent.WaitOne();
                if (IsPrime(current))
                {
                    if (resultbox.InvokeRequired)
                    {
                        resultbox.Invoke(new MethodInvoker(() =>
                        {
                            resultbox.AppendText(current + Environment.NewLine);
                        }));
                    }
                    else
                    {
                        resultbox.AppendText(current + Environment.NewLine);
                    }
                }

                current++;

                if (end.HasValue && current > end.Value)
                {
                    break; 
                }
            }
        }

        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            int sqrt = (int)Math.Sqrt(number);
            for (int i = 3; i <= sqrt; i += 2)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

        private void startfib_Click(object sender, EventArgs e)
        {
            if (fibonacciThread != null && fibonacciThread.IsAlive)
            {
                MessageBox.Show("Генерация чисел Фибоначчи уже запущена!");
                return;
            }

            resultbox.Clear();

            int lowerBound = 2; 
            if (!string.IsNullOrWhiteSpace(duwnlimit.Text))
            {
                if (int.TryParse(duwnlimit.Text, out int parsedLower) && parsedLower >= 0)
                {
                    lowerBound = parsedLower;
                }
                else
                {
                    MessageBox.Show("Некорректное значение нижнего предела. Используем 0.");
                }
            }

            int? upperBound = null;
            if (!string.IsNullOrWhiteSpace(uplimit.Text))
            {
                if (int.TryParse(uplimit.Text, out int parsedUpper))
                {
                    if (parsedUpper >= lowerBound)
                        upperBound = parsedUpper;
                }
            }

            fibonacciThread = new Thread(() => GenerateFibonacci(lowerBound, upperBound));
            fibonacciThread.IsBackground = true;
            fibonacciThread.Start();
        }
        private void GenerateFibonacci(int start, int? end)
        {
            long a = 0;
            long b = 1;
            long next;

            while (true)
            {
                primePauseEvent.WaitOne();
                long fibNumber = a;

                if (fibNumber >= start)
                {
                    if (!end.HasValue || fibNumber <= end.Value)
                    {
                        if (resultbox.InvokeRequired)
                        {
                            resultbox.Invoke(new MethodInvoker(() =>
                            {
                                resultbox.AppendText(fibNumber + Environment.NewLine);
                            }));
                        }
                        else
                        {
                            resultbox.AppendText(fibNumber + Environment.NewLine);
                        }
                    }
                }

                next = a + b;
                a = b;
                b = next;

                if (end.HasValue && a > end.Value)
                    break;
            }
        }
        private void StopAllThreads()
        {
            if (primeThread != null && primeThread.IsAlive)
            {
                primePauseEvent.Reset(); 
                primeThread.Join();
                primeThread = null;
            }

            if (fibonacciThread != null && fibonacciThread.IsAlive)
            {
                fibonacciPauseEvent.Reset();
                fibonacciThread.Join();
                fibonacciThread = null;
            }
        }

        private void RestartStreams()
        {
            int lowerBoundPrime = 2; 
            if (!string.IsNullOrWhiteSpace(duwnlimit.Text))
            {
                if (!int.TryParse(duwnlimit.Text, out lowerBoundPrime) || lowerBoundPrime < 2)
                    lowerBoundPrime = 2;
            }

            int? upperBoundPrime = null;
            if (!string.IsNullOrWhiteSpace(uplimit.Text))
            {
                if (int.TryParse(uplimit.Text, out int parsedUpper))
                {
                    if (parsedUpper >= lowerBoundPrime)
                        upperBoundPrime = parsedUpper;
                }
            }

            int lowerBoundFibo = 0; 
            if (!string.IsNullOrWhiteSpace(duwnlimit.Text))
            {
                if (!int.TryParse(duwnlimit.Text, out lowerBoundFibo) || lowerBoundFibo < 0)
                    lowerBoundFibo = 0;
            }

            int? upperBoundFibo = null;
            if (!string.IsNullOrWhiteSpace(uplimit.Text))
            {
                if (int.TryParse(uplimit.Text, out int parsedUpper))
                {
                    if (parsedUpper >= lowerBoundFibo)
                        upperBoundFibo = parsedUpper;
                }
            }

            StopAllThreads();

            primeThread = new Thread(() => GeneratePrimes(lowerBoundPrime, upperBoundPrime));
            primeThread.IsBackground = true;
            primeThread.Start();

            fibonacciThread = new Thread(() => GenerateFibonacci(lowerBoundFibo, upperBoundFibo));
            fibonacciThread.IsBackground = true;
            fibonacciThread.Start();
        }
        private void startbuttonstop_Click(object sender, EventArgs e)
        {
            primePauseEvent.Reset();
        }

        private void startfibstop_Click(object sender, EventArgs e)
        {
            fibonacciPauseEvent.Reset();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            primePauseEvent.Set();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            fibonacciPauseEvent.Set();
        }

        private void resetpr_Click(object sender, EventArgs e)
        {
            RestartStreams();
        }

        private void resetfib_Click(object sender, EventArgs e)
        {
            RestartStreams();
        }
    }
}
