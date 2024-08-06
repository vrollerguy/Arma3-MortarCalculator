using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

//Доперенести на сайт
namespace Calculator_cool
{
    public partial class Form1 : Form
    {
        //Таблицы поправок для каждого типа снарядов
        int[,] base_range_B14 =
            {
            {150, 383, 2, 47, 11, 0, 3, 1, 1, 0},
            {200, 430, 2, 48, 15, 0, 3, 1, 1, 0},
            {250, 479, 2, 50, 20, 0, 2, 1, 1, 0},
            {300, 530, 1, 54, 25, 0, 2, 1, 1, 0},
            {350, 585, 1, 59, 33, 0, 1, 1, 1, 0},
            {400, 646, 1, 67, 43, 0, 1, 1, 1, 0},
            {450, 718, 1, 83, 58, 0, 1, 1, 2, 0},
            {500, 811, 1, 155, 88, 0, 1, 1, 2, 0},
            {543, 999, 1, 146, 0, 0, 1, 1, 2, 0},
            };
        int[,] first_range_B14 =
            {
            {350, 364, 4, 17, 4, 0, 6, 3, 2, 0},
            {400, 380, 3, 17, 4, 0, 6, 3, 3, 1},
            {450, 396, 3, 18, 5, 0, 5, 3, 3, 1},
            {500, 414, 3, 18, 6, 0, 5, 3, 3, 1},
            {550, 431, 3, 18, 6, 0, 4, 3, 4, 1},
            {600, 448, 3, 18, 6, 0, 4, 3, 4, 1},
            {650, 467, 3, 18, 8, 0, 4, 3, 4, 1},
            {700, 484, 3, 19, 8, 0, 3, 3, 5, 1},
            {750, 503, 3, 20, 9, 0, 3, 3, 5, 1},
            {800, 522, 3, 20, 10, 0, 3, 3, 5, 1},
            {850, 542, 3, 21, 11, 0, 3, 3, 6, 1},
            {900, 563, 3, 21, 12, 0, 3, 3, 6, 1},
            {950, 583, 3, 22, 13, 0, 2, 3, 6, 1},
            {1000, 605, 3, 23, 14, 0, 2, 3, 7, 1},
            {1050, 628, 3, 24, 16, 0, 2, 3, 7, 1},
            {1100, 652, 3, 25, 18, 0, 2, 3, 7, 2},
            {1150, 677, 2, 27, 20, 0, 2, 4, 8, 2},
            {1200, 704, 2, 29, 22, 0, 2, 4, 8, 2},
            {1250, 733, 2, 31, 26, 0, 2, 4, 8, 2},
            {1300, 766, 2, 35, 31, 0, 2, 4, 9, 2},
            {1350, 802, 2, 41, 37, 0, 2, 4, 9, 2},
            {1400, 846, 2, 52, 47, 0, 1, 4, 9, 2},
            {1450, 906, 1, 91, 69, 0, 1, 4, 10, 2},
            };
        int[,] second_range_B14 =
            {
            {500, 353, 5, 11, 3, 0, 9, 5, 4, 1},
            {550, 364, 5, 11, 3, 0, 8, 5, 5, 1},
            {600, 375, 5, 11, 3, 0, 7, 5, 5, 1},
            {650, 385, 5, 11, 3, 0, 7, 5, 6, 1},
            {700, 396, 5, 11, 3, 0, 6, 5, 6, 1},
            {750, 407, 5, 11, 3, 0, 6, 5, 7, 2},
            {800, 418, 5, 11, 3, 0, 6, 5, 7, 2},
            {850, 429, 5, 11, 4, 0, 5, 5, 8, 2},
            {900, 440, 5, 12, 4, 0, 5, 5, 8, 2},
            {950, 451, 5, 12, 4, 0, 5, 5, 9, 2},
            {1000, 463, 5, 12, 5, 0, 4, 6, 9, 2},
            {1050, 475, 5, 12, 6, 0, 4, 6, 10, 2},
            {1100, 487, 5, 12, 6, 0, 4, 6, 10, 2},
            {1150, 498, 5, 13, 6, 0, 4, 6, 10, 2},
            {1200, 511, 5, 13, 6, 0, 4, 6, 11, 3},
            {1250, 523, 5, 13, 6, 0, 4, 6, 11, 3},
            {1300, 536, 4, 13, 7, 0, 3, 6, 12, 3},
            {1350, 548, 4, 13, 7, 0, 3, 6, 12, 3},
            {1400, 561, 4, 14, 7, 0, 3, 6, 13, 3},
            {1450, 575, 4, 14, 9, 0, 3, 6, 13, 3},
            {1500, 588, 4, 14, 9, 0, 3, 6, 14, 3},
            {1400, 846, 2, 52, 47, 0, 1, 4, 9, 2},
            {1450, 906, 1, 91, 69, 0, 1, 4, 10, 2},
            {1550, 603, 4, 15, 9, 0, 3, 6, 14, 3},
            {1600, 617, 4, 15, 9, 0, 3, 6, 15, 3},
            {1650, 632, 4, 16, 11, 0, 3, 7, 15, 4},
            {1700, 648, 4, 16, 11, 0, 3, 7, 16, 4},
            {1750, 663, 4, 17, 11, 0, 3, 7, 16, 4},
            {1800, 680, 3, 18, 13, 0, 2, 7, 17, 4},
            {1850, 698, 3, 18, 14, 0, 2, 7, 17, 4},
            {1900, 715, 3, 19, 15, 0, 2, 7, 18, 4},
            {1950, 735, 3, 20, 17, 0, 2, 7, 18, 4},
            {2000, 755, 3, 21, 18, 0, 2, 7, 18, 4},
            {2050, 777, 3, 24, 21, 0, 2, 7, 19, 4},
            {2100, 801, 3, 25, 24, 0, 2, 7, 19, 4},
            {2150, 826, 2, 29, 27, 0, 2, 7, 20, 5},
            {2200, 857, 2, 34, 33, 0, 2, 7, 20, 5},
            {2250, 893, 2, 44, 42, 0, 2, 7, 20, 5},
            {2300, 944, 1, 67, 60, 0, 2, 7, 21, 5},
            };
        int[,] third_range_B14 =
            {
            {650, 350, 7, 9, 2, 0, 10, 8, 7, 2},
            {700, 358, 7, 9, 2, 0, 10, 8, 8, 2},
            {750, 366, 7, 9, 2, 0, 9, 8, 8, 2},
            {800, 375, 7, 9, 3, 0, 9, 8, 9, 2},
            {850, 383, 7, 9, 3, 0, 8, 8, 9, 2},
            {900, 391, 7, 9, 3, 0, 8, 8, 10, 2},
            {950, 399, 7, 9, 3, 0, 7, 8, 11, 3},
            {1000, 407, 7, 9, 3, 0, 7, 8, 11, 3},
            {1050, 415, 7, 9, 3, 0, 7, 8, 12, 3},
            {1100, 424, 6, 9, 3, 0, 6, 8, 12, 3},
            {1150, 432, 6, 9, 3, 0, 6, 8, 13, 3},
            {1200, 440, 6, 9, 3, 0, 6, 8, 13, 3},
            {1250, 448, 6, 9, 3, 0, 6, 8, 14, 3},
            {1300, 457, 6, 9, 3, 0, 5, 8, 15, 4},
            {1350, 466, 6, 9, 3, 0, 5, 9, 15, 4},
            {1400, 475, 6, 9, 3, 0, 5, 9, 16, 4},
            {1450, 484, 6, 10, 3, 0, 5, 9, 16, 4},
            {1500, 493, 6, 10, 4, 0, 5, 9, 17, 4},
            {1550, 502, 6, 10, 4, 0, 4, 9, 17, 4},
            {1600, 511, 6, 10, 4, 0, 4, 9, 18, 4},
            {1650, 520, 6, 10, 5, 0, 4, 9, 19, 5},
            {1700, 530, 6, 10, 5, 0, 4, 9, 19, 5},
            {1750, 539, 6, 10, 5, 0, 4, 9, 20, 5},
            {1800, 550, 6, 10, 6, 0, 4, 9, 20, 5},
            {1850, 559, 6, 10, 6, 0, 4, 9, 21, 5},
            {1900, 569, 5, 11, 6, 0, 4, 9, 22, 5},
            {1950, 580, 5, 11, 6, 0, 4, 9, 22, 5},
            {2000, 590, 5, 11, 6, 0, 3, 10, 23, 6},
            {2050, 601, 5, 11, 7, 0, 3, 10, 23, 6},
            {2100, 611, 5, 11, 7, 0, 3, 10, 24, 6},
            {2150, 623, 5, 12, 8, 0, 3, 10, 24, 6},
            {2200, 634, 5, 12, 8, 0, 3, 10, 25, 6},
            {2250, 646, 5, 12, 8, 0, 3, 10, 26, 6},
            {2300, 657, 5, 13, 9, 0, 3, 10, 26, 6},
            {2350, 670, 5, 13, 9, 0, 3, 10, 27, 7},
            {2400, 682, 4, 13, 9, 0, 3, 10, 27, 7},
            {2450, 695, 4, 14, 10, 0, 3, 10, 28, 7},
            {2500, 708, 4, 14, 11, 0, 3, 10, 28, 7},
            {2550, 722, 4, 15, 11, 0, 3, 10, 29, 7},
            {2600, 737, 4, 16, 12, 0, 3, 10, 30, 7},
            {2650, 752, 4, 16, 13, 0, 2, 10, 30, 7},
            {2700, 769, 4, 17, 14, 0, 2, 10, 31, 8},
            {2750, 785, 3, 18, 16, 0, 2, 10, 31, 8},
            {2800, 804, 3, 20, 17, 0, 2, 10, 32, 8},
            {2900, 845, 3, 23, 22, 0, 2, 10, 33, 8},
            {2950, 868, 2, 26, 25, 0, 2, 10, 33, 8},
            {3000, 896, 2, 32, 31, 0, 2, 10, 33, 8},
            {3050, 930, 2, 43, 40, 0, 2, 10, 34, 8},
            {3100, 981, 1, 48, 61, 0, 2, 10, 34, 8}
            };
        int[,] long_range_B14 =
                {
                {800, 347, 9, 7, 1, 0, 12, 11, 11, 3},
                {850, 354, 8, 7, 1, 0, 12, 11, 11, 3},
                {900, 361, 8, 7, 2, 0, 11, 12, 12, 3},
                {950, 366, 8, 7, 2, 0, 10, 11, 13, 3},
                {1000, 373, 8, 7, 2, 0, 10, 11, 13, 3},
                {1050, 379, 8, 7, 2, 0, 9, 11, 14, 4},
                {1100, 385, 8, 7, 2, 0, 9, 11, 15, 4},
                {1150, 392, 8, 7, 2, 0, 9, 11, 15, 4},
                {1200, 399, 8, 7, 2, 0, 8, 11, 16, 4},
                {1250, 405, 8, 7, 2, 0, 8, 11, 17, 4},
                {1300, 412, 8, 7, 3, 0, 8, 11, 17, 4},
                {1350, 418, 8, 7, 3, 0, 7, 11, 18, 5},
                {1400, 425, 8, 7, 3, 0, 7, 12, 19, 5},
                {1450, 432, 8, 7, 3, 0, 7, 12, 19, 5},
                {1500, 438, 8, 7, 3, 0, 7, 12, 20, 5},
                {1550, 445, 8, 7, 3, 0, 6, 12, 21, 5},
                {1600, 451, 8, 7, 3, 0, 6, 12, 21, 5},
                {1650, 459, 8, 7, 3, 0, 6, 12, 22, 6},
                {1700, 465, 8, 7, 3, 0, 6, 12, 23, 6},
                {1750, 473, 8, 7, 3, 0, 6, 12, 23, 6},
                {1800, 479, 8, 7, 3, 0, 6, 12, 24, 6},
                {1850, 487, 8, 8, 3, 0, 5, 12, 25, 6},
                {1900, 494, 7, 8, 3, 0, 5, 12, 25, 6},
                {1950, 501, 7, 8, 3, 0, 5, 12, 26, 7},
                {2000, 509, 7, 8, 3, 0, 5, 12, 27, 7},
                {2050, 516, 7, 8, 3, 0, 5, 13, 27, 7},
                {2100, 523, 7, 8, 3, 0, 5, 13, 28, 7},
                {2150, 531, 7, 8, 3, 0, 5, 13, 29, 7},
                {2200, 539, 7, 8, 4, 0, 5, 13, 30, 8},
                {2250, 546, 7, 8, 4, 0, 4, 13, 30, 8},
                {2300, 554, 7, 9, 4, 0, 4, 13, 31, 8},
                {2350, 562, 7, 9, 4, 0, 4, 13, 32, 8},
                {2400, 570, 7, 9, 5, 0, 4, 13, 32, 8},
                {2450, 578, 7, 9, 5, 0, 4, 13, 33, 8},
                {2500, 586, 7, 9, 5, 0, 4, 13, 34, 9},
                {2550, 595, 6, 9, 5, 0, 4, 13, 34, 9},
                {2600, 603, 6, 9, 5, 0, 4, 13, 35, 9},
                {2650, 612, 6, 9, 5, 0, 4, 13, 36, 9},
                {2700, 621, 6, 9, 6, 0, 4, 14, 36, 9},
                {2750, 629, 6, 10, 6, 0, 4, 14, 37, 9},
                {2800, 639, 6, 10, 6, 0, 3, 14, 38, 10},
                {2850, 648, 6, 10, 6, 0, 3, 14, 38, 10},
                {2900, 657, 6, 10, 6, 0, 3, 14, 39, 10},
                {2950, 667, 6, 10, 7, 0, 3, 14, 40, 10},
                {3000, 677, 5, 10, 7, 0, 3, 14, 41, 10},
                {3050, 687, 5, 11, 7, 0, 3, 14, 41, 10},
                {3100, 698, 5, 11, 8, 0, 3, 14, 42, 11},
                {3150, 708, 5, 11, 8, 0, 3, 14, 43, 11},
                {3200, 719, 5, 12, 9, 0, 3, 14, 43, 11},
                {3250, 731, 5, 12, 9, 0, 3, 14, 44, 11},
                {3300, 743, 5, 12, 10, 0, 3, 14, 44, 11},
                {3350, 755, 5, 13, 10, 0, 3, 14, 45, 11},
                {3400, 768, 4, 14, 11, 0, 3, 14, 46, 12},
                {3450, 781, 4, 14, 12, 0, 3, 14, 46, 12},
                {3500, 794, 4, 14, 12, 0, 3, 14, 47, 12},
                {3550, 809, 4, 16, 13, 0, 3, 14, 48, 12},
                {3600, 825, 4, 17, 15, 0, 2, 14, 48, 12},
                {3650, 841, 3, 17, 16, 0, 2, 14, 49, 12},
                {3700, 859, 3, 19, 17, 0, 2, 14, 49, 13},
                {3750, 878, 3, 21, 20, 0, 2, 14, 50, 13},
                {3800, 900, 3, 24, 23, 0, 2, 14, 50, 13},
                {3850, 926, 2, 30, 28, 0, 2, 14, 51, 13},
                {3900, 959, 2, 37, 38, 0, 2, 13, 51, 13},
                {3950, 999, 1, 37, 50, 0, 2, 13, 51, 13}
                };
        int[,] table_for_copy = { };
        static double RoundToNearest(double number, int baseValue)
        {
            return baseValue * Math.Round(number / baseValue);
        }





        private bool isDragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;
        private float scale = 1f; // Коэффициент масштабирования  
        private const float scaleFactor = 0.1f; // Шаг изменения масштаба  
        private System.Drawing.Image image;
        private Timer clickTimer; // Таймер для обработки двойных кликов  
        private const int clickDelay = 300; // Задержка для одиночного клика  


        public Form1()
        {
            InitializeComponent();
            image = System.Drawing.Image.FromFile("C:\\Users\\User\\Downloads\\stratis.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.Paint += PictureBox1_Paint;
            pictureBox1.MouseDown += PictureBox1_MouseDown;
            pictureBox1.MouseMove += PictureBox1_MouseMove;//                                         Это для работы карты
            pictureBox1.MouseUp += PictureBox1_MouseUp;
            pictureBox1.MouseWheel += PictureBox1_MouseWheel;

            this.DoubleBuffered = true;

            clickTimer = new Timer();
            clickTimer.Interval = clickDelay;
            clickTimer.Tick += ClickTimer_Tick;
        }

        // Переменная для хранения координатов клика  
        private Point clickPoint;
        private bool singleClick = false;
        void setMortarCoordinates(string text, out int x, out int y)
        {
            string[] numbers = text.Split('-');

            if (numbers.Length == 2)
            {
                x = int.Parse(numbers[0]);
                y = int.Parse(numbers[1]);
            }
            else
            {
                // Обработка случая, когда введенный текст не соответствует ожидаемому формату
                x = 0; // значение по умолчанию
                y = 0; // значение по умолчанию
            }
        }//Для получения координат
        void setAzimuth(int mort_x, int mort_y, int gol_x, int gol_y, ref double A_goal)//Для расчета азимута на цель
        {
            double adjacent = Math.Abs(mort_x - gol_x);
            bool coord_X = false, coord_Y = false;
            double opposite = Math.Abs(mort_y - gol_y);
            if (mort_x - gol_x > 0)
            {
                coord_X = true;
            }
            if (mort_y - gol_y > 0)
            {
                coord_Y = true;
            }
            double angleRadians = Math.Atan(opposite / adjacent);
            double angleDegrees = angleRadians * (180.0 / Math.PI);
            double angle = angleDegrees;
            if (coord_X && !coord_Y)
            {
                angle = Math.Abs(angle + 270);
            }//Для расчета углов
            if (coord_X && coord_Y)
            {
                angle = Math.Abs(angle + 180);
            }
            if (!coord_X && !coord_Y)
            {
                angle = Math.Abs(angle);
            }
            if (!coord_X && coord_Y)
            {
                angle = Math.Abs(angle + 90);
            }
            A_goal = Math.Round(angle / 6, 2) * 100;
        }
        void setDistance(int mortar_X, int mortar_Y, int goal_X, int goal_Y, out double searchvalue)//Для расчета дистанции до цели
        {
            searchvalue = Math.Sqrt(Math.Pow(goal_X - mortar_X, 2) + Math.Pow(goal_Y - mortar_Y, 2));//  3
            searchvalue *= 10;// Рпсстояние до цели(Проверенно)
            searchvalue = RoundToNearest(searchvalue, 50);
            double ss = searchvalue;
            //MessageBox.Show(ss.ToString());
        }
        void calculateAbsoluteHeight(double goalheight, double mortarheight, int Ph_thousand_tab, out double height_absol)
        {
            height_absol = ((goalheight - mortarheight) / 100) * Ph_thousand_tab;
        }//Вчисление разницы высот
        private void Calculate_Click(object sender, EventArgs e)
        {
            double scoupe = 0;
            int X_thousand_table = 0;
            int Ph_thousand_table = 0;
            int Zw_Table = 0;
            int Xw_table = 0;
            int Xt_Table = 0;
            int Xh_Table = 0;
            double clinometer = 0;
            double landmark;
            double landmark_wind;
            double temperature;
            double height_absolute = 0;
            int system = 6000;

            int wind_prodol;
            int wind_bok;
            int nominator;
            int denominator;
            double pressure;
            double searchValue = 1000;
            double A_goal = 0.0;
            double angle_wind_for_table;

            int mortar_X = 010;
            int mortar_Y = 010;
            int goal_X = 010;
            int goal_Y = 010;

            // Получение значений из текстовых полей
            string text = mortartext.Text;
            setMortarCoordinates(text, out mortar_X, out mortar_Y);
            text = goaltext.Text;
            setMortarCoordinates(text, out goal_X, out goal_Y);

            double mortarheightValue = double.Parse(mortarheight.Text);
            double goalheightValue = double.Parse(goalheight.Text);

            setAzimuth(mortar_X, mortar_Y, goal_X, goal_Y, ref A_goal);

            // Вычисление радиуса окружности
            setDistance(mortar_X, mortar_Y, goal_X, goal_Y, out searchValue);
            int SelectedSystem = comboBox2.SelectedIndex;
            switch (SelectedSystem)
            {
                case 0:
                    system = 6000; break;//если оруде с Рус системой исчисления
                case 1:
                    system = 6400; break;//если оруде с Амер системой исчисления
            }
            int row = -1;
            int SelectedTableForAmmo = comboBox1.SelectedIndex;
            switch (SelectedTableForAmmo)
            {
                case 0:
                    table_for_copy = base_range_B14;
                    break;
                case 1:
                    table_for_copy = first_range_B14;
                    break;
                case 2:
                    table_for_copy = second_range_B14;
                    break;
                case 3:
                    table_for_copy = third_range_B14;
                    break;
                case 4:
                    table_for_copy = long_range_B14;
                    break;
            }
            
            for (int i = 0; i < table_for_copy.GetLength(0); i++)
            {
                if (table_for_copy[i, 0] == searchValue)
                {
                    row = i;
                    break;
                }
            }
            //MessageBox.Show(searchValue.ToString());
            //MessageBox.Show(table_for_copy[0, 0].ToString());
            if (row != -1)
            {
                scoupe = table_for_copy[row, 1];
                X_thousand_table = table_for_copy[row, 2];
                Ph_thousand_table = table_for_copy[row, 4];
                Zw_Table = table_for_copy[row, 6];
                Xw_table = table_for_copy[row, 7];
                Xt_Table = table_for_copy[row, 8];
                Xh_Table = table_for_copy[row, 9];

            }
            else
            {
                MessageBox.Show("Дистанция в таблице не найдена");
            }
            calculateAbsoluteHeight(goalheightValue, mortarheightValue, Ph_thousand_table, out height_absolute);
            scoupe = scoupe + height_absolute;

            landmark = double.Parse(orientir.Text);//                                               6
            landmark = landmark / 360 * system;
            double result = A_goal - landmark + system / 2;//                                         7


            if (result > 6000)
            {
                result -= 6000;
                clinometer = result;
            }
            if (result < 0)
            {
                result += 6000;
                clinometer = result;
            } //                                     8 
            else
            {
                clinometer = result;
            }



            int tempValue = int.Parse(temp.Text);
            int phasValue = int.Parse(phas.Text);


            temperature = ((tempValue - 15.0) / 10.0) * Xt_Table;//       9


            pressure = ((1013.25 - phasValue) / 10.0) * Xh_Table;//   10



            int windspeedValue = int.Parse(windspeed.Text);
            double windangleValue = int.Parse(windangle.Text);

            landmark_wind = windangleValue / 360 * 6000;//            11



            angle_wind_for_table = A_goal - landmark_wind;//          12
            int num = (int)Math.Round(angle_wind_for_table);
            int numberOfDigits = (int)Math.Floor(Math.Log10(num)) + 1; // Получение количества цифр в числе
            int firstTwoDigits = num / (int)Math.Pow(10, numberOfDigits - 2); // Получение первых двух цифр

            //
            //// Создание массива данных
            int[,] WindArray =
            {
                {0, 30, 30, 60, 10, 20, 30, 40, 50},
                {1, 29, 31, 59, 10, 20, 30, 40, 51},
                {2, 28, 32, 58, 10, 20, 31, 41, 51},
                {3, 27, 33, 57, 10, 21, 31, 41, 52},
                {4, 26, 34, 56, 10, 21, 31, 42, 52},
                {5, 25, 35, 55, 10, 21, 32, 32, 43},
                {6, 24, 36, 54, 11, 21, 22, 32, 43},
                {7, 23, 37, 53, 11, 11, 22, 33, 43},
                {8, 22, 38, 52, 11, 11, 22, 33, 34},
                {9, 21, 39, 51, 11, 12, 22, 23, 34},
                {10, 20, 40, 50, 91, 12, 23, 23, 34},
                {11, 19, 41, 49, 91, 12, 13, 24, 25},
                {12, 18, 42, 48, 91, 12, 13, 14, 25},
                {13, 17, 43, 47, 91, 92, 13, 14, 15},
                {14, 16, 44, 46, 91, 92, 93, 04, 15},
                {15, 15, 45, 45, 91, 92, 93, 94, 05}
            };

            // Поиск числа в первых четырех колонках
            int location = 0;
            bool minus = false;
            for (int i = 0; i < WindArray.GetLength(0); i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (WindArray[i, j] == firstTwoDigits)
                    {
                        location = i;
                        if (j == 0 || j == 3) { minus = true; }
                        break;
                    }
                }
            }
            num = WindArray[location, windspeedValue + 3];
            nominator = num / 10;
            if (minus) { nominator *= -1; }
            if (nominator == 9)
            { nominator = 0; }
            denominator = num % 10;//                                 13
            if (windangleValue > 180) { denominator *= -1; }

            wind_prodol = Xw_table * nominator;//                     14

            double meteo_1 = (pressure + temperature + wind_prodol) / X_thousand_table;// 15
            scoupe -= meteo_1;//                                      16



            wind_bok = Zw_Table * denominator;//                      17
            scoupe = (int)Math.Ceiling(scoupe);//прицел
            clinometer += wind_bok;//                                 18
            clinometer = (int)Math.Ceiling(clinometer);//Угломер


            textBox1.Text = clinometer.ToString();
            textBox2.Text = scoupe.ToString();
        }
        void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Рисуем изображение с учетом масштаба  
            g.DrawImage(image, new Rectangle(0, 0, (int)(image.Width * scale), (int)(image.Height * scale)));

            Pen pen = new Pen(Color.Black, 1); // Цвет сетки и толщина линий  
            float step = 520f * scale; // Начальный шаг  

            // Отрисовка сетки по ширине изображения  
            for (int x = 2; x <= (int)(image.Width * scale); x += (int)step)
            {
                // Рисуем вертикальные линии  
                //g.DrawLine(pen, x, 0, x, (int)(image.Height * scale));

                // Форматируем номер  
                string number = (x / (int)step).ToString("D3");
                int textX = x;

                // Проверяем, помещается ли число в PictureBox и рисуем его с учетом смещения  
                if (textX < 0) textX = 0; // Ограничение по левому краю  
                if (textX + TextRenderer.MeasureText(number, this.Font).Width > pictureBox1.Width)
                    textX = pictureBox1.Width - TextRenderer.MeasureText(number, this.Font).Width; // Ограничение по правому краю  

                g.DrawString(number, this.Font, Brushes.Black, textX, 5); // Печатаем число чуть выше линии  

                // Увеличиваем шаг на 0.1f  
                //step += 1.1f * scale;
            }
            //MessageBox.Show(image.Width.ToString());
            // Сбрасываем шаг для вертикальной сетки  
            step = 520f * scale;

            // Отрисовка сетки по высоте изображения  
            for (int y = 0; y <= (int)(image.Height * scale); y += (int)step)
            {
                // Рисуем горизонтальные линии  
                //g.DrawLine(pen, 0, (int)(image.Height * scale) - y, (int)(image.Width * scale), (int)(image.Height * scale) - y);

                // Форматируем номер  
                string number = (y / (int)step).ToString("D3");
                int textY = (int)(image.Height * scale) - y - this.Font.Height / 2;

                // Проверяем, помещается ли число в PictureBox и рисуем его с учетом смещения  
                if (textY < 0) textY = 0; // Ограничение по верхнему краю  
                if (textY + this.Font.Height > pictureBox1.Height)
                    textY = pictureBox1.Height - this.Font.Height; // Ограничение по нижнему краю  

                g.DrawString(number, this.Font, Brushes.Black, 5, textY); // Печатаем число чуть левее линии  

                // Увеличиваем шаг на 0.1f  
                //step += 0.1f * scale;
            }
        }
        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            // Проверка нажатия левой кнопкой мыши  
            if (e.Button == MouseButtons.Right)
            {
                // Получаем координаты нажатой точки  
                clickPoint = e.Location; // Присваиваем переменной координаты клика  

            }
        }// Обработчик клика мышью  
        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (clickTimer.Enabled)
                {
                    clickTimer.Stop();
                    singleClick = false; // Двойной клик обработан; не показываем сообщение  
                }
                else
                {
                    singleClick = true; // Первый клик  
                    clickPoint = e.Location; // Сохраняем координаты клика  
                    clickTimer.Start(); // Запускаем таймер  
                }
            }
            else if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragCursorPoint = Cursor.Position;
                dragFormPoint = pictureBox1.Location;
            }
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point difference = Cursor.Position - new Size(dragCursorPoint);
                pictureBox1.Location = new Point(dragFormPoint.X + difference.X, dragFormPoint.Y + difference.Y);
            }
        }
        private void ClickTimer_Tick(object sender, EventArgs e)
        {
            clickTimer.Stop(); // Остановить таймер, когда задержка прошла  
            if (singleClick)
            {
                // Получаем высоту изображения  
                float imageHeight = image.Height * scale; // Учитываем масштабирование  

                // Вычисляем координаты в зависимости от нижнего левого угла  
                float adjustedY = imageHeight - clickPoint.Y;
                
                //Console.WriteLine($"Координаты клика: {clickPoint.X}, {clickPoint.Y}");
                goaltext.Text = ($"{ Math.Ceiling((clickPoint.X / scale / 520) * 100)}-{Math.Ceiling((adjustedY / scale / 520) * 100)}");
            }
            singleClick = false;
        }

        private void PictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private float maxScale = 5.0f; // Максимальный масштаб  

        private void PictureBox1_MouseWheel(object sender, MouseEventArgs e)
        {
            // Получаем позицию курсора относительно PictureBox  
            Point cursorPosition = e.Location;

            // Вычисляем старые размеры изображения  
            float oldScale = scale;

            // Изменение масштаба при прокрутке колесика мыши  
            if (e.Delta > 0) // Прокрутка вперед  
            {
                scale = Math.Min(maxScale, scale + scaleFactor); // Устанавливаем максимум  
            }
            else if (e.Delta < 0) // Прокрутка назад  
            {
                scale = Math.Max(0.1f, scale - scaleFactor); // Не даем сделать масштаб меньше 0.1  
            }
            Console.WriteLine($"Значение переменной: {scale}");
            // Если изображение слишком маленькое, то увеличиваем размер PictureBox  
            float newWidth = image.Width * scale;
            float newHeight = image.Height * scale;

            // Установим размер PictureBox Так, чтобы он всегда показывал изображение целиком  
            pictureBox1.Size = new Size((int)newWidth, (int)newHeight);

            // Вычисляем новое положение для центрирования масштабирования  
            float offsetX = (cursorPosition.X - pictureBox1.Location.X) * (scale / oldScale - 1);
            float offsetY = (cursorPosition.Y - pictureBox1.Location.Y) * (scale / oldScale - 1);

            // Обновляем позицию PictureBox, чтобы правильно центрировать изображение  
            pictureBox1.Location = new Point((int)(pictureBox1.Location.X - offsetX), (int)(pictureBox1.Location.Y - offsetY));

            pictureBox1.Invalidate(); // Перерисовка PictureBox  
        }
    }
}
