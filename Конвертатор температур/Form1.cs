using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Конвертатор_температур
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Принудительно привязываем загрузку формы и клик по кнопке
            this.Load += Form1_Load;
            button1.Click += button1_Click;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Заменяем точку на запятую для корректного чтения дробных чисел
            string input = textBox1.Text.Replace('.', ',');

            // Проверяем, введено ли корректное число
            if (!double.TryParse(input, out double inputValue))
            {
                MessageBox.Show("Пожалуйста, введите корректное числовое значение.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fromUnit = comboBox1.SelectedItem.ToString();
            string toUnit = comboBox2.SelectedItem.ToString();

            // 1. Переводим исходное значение в градусы Цельсия
            double valueInCelsius = 0;
            switch (fromUnit)
            {
                case "Цельсий (°C)":
                    valueInCelsius = inputValue;
                    break;
                case "Фаренгейт (°F)":
                    valueInCelsius = (inputValue - 32) * 5.0 / 9.0;
                    break;
                case "Кельвин (K)":
                    valueInCelsius = inputValue - 273.15;
                    break;
                case "Реомюр (°Ré)":
                    valueInCelsius = inputValue * 1.25;
                    break;
            }

            // Проверяем, не ниже ли температура абсолютного нуля (-273.15 °C)
            if (valueInCelsius < -273.15)
            {
                MessageBox.Show("Температура не может быть ниже абсолютного нуля (-273,15 °C).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Переводим из градусов Цельсия в целевую единицу
            double result = 0;
            switch (toUnit)
            {
                case "Цельсий (°C)":
                    result = valueInCelsius;
                    break;
                case "Фаренгейт (°F)":
                    result = (valueInCelsius * 9.0 / 5.0) + 32;
                    break;
                case "Кельвин (K)":
                    result = valueInCelsius + 273.15;
                    break;
                case "Реомюр (°Ré)":
                    result = valueInCelsius * 0.8;
                    break;
            }

            textBox2.Text = Math.Round(result, 2).ToString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
              string[] units = { "Цельсий (°C)", "Фаренгейт (°F)", "Кельвин (K)", "Реомюр (°Ré)" };

                comboBox1.Items.Clear();
                comboBox2.Items.Clear();

                comboBox1.Items.AddRange(units);
                comboBox2.Items.AddRange(units);

                comboBox1.SelectedIndex = 0;
                comboBox2.SelectedIndex = 1;

                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

                textBox2.ReadOnly = true;
            }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    }

