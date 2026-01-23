using System;
using System.Collections.Generic;
using System.Linq; 
using MaterialSkin;
using MaterialSkin.Controls;
using System.Windows.Forms;

namespace Task5._2
{
    public partial class Form1 : MaterialForm
    {
        public Form1()
        {
            InitializeComponent();
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 11, 2, 5, 6, 7, 9, 1, 100 };


            ArraySort sorter = new ArraySort();
            int[] sortedNumbers = sorter.DescendingOrder(numbers);

            listBoxResults.Items.Clear();

            foreach (int n in sortedNumbers)
            {
                listBoxResults.Items.Add(new MaterialListBoxItem(n.ToString()));
            }
        }

        public class ArraySort
        {
            public int[] DescendingOrder(int[] numbers)
            {
                int n = numbers.Length;
                for (int i = 0; i < n - 1; i++)
                {
                    bool swapped = false;
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (numbers[j] < numbers[j + 1])
                        {
                            int temp = numbers[j];
                            numbers[j] = numbers[j + 1];
                            numbers[j + 1] = temp;
                            swapped = true;
                        }
                    }
                    if (!swapped) break;
                }
                return numbers;
            }
        }

    }
}

