using System.Data.Common;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace שאלון_מתמטיקה_הגשת_ציון
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        int count = 0; // סופר תרילים
        int count_right = 0; // סופר תשובות נכונות
        int cou_wong = 0; //סופר את כמות הפעמים שהמשתמש טעה
        private void Bdika_ans(object sender, RoutedEventArgs e)
        {
            int n1 = int.Parse(num1.Text);
            int n2 = int.Parse(num2.Text);
            double answer = 0;
            string pula1 = peula.Text;
            

            if (pula1 == "+")
                answer = n1 + n2;
            else if (pula1 == "-")
                answer = n1 - n2;
            else if (pula1 == "*")
                answer = n1 * n2;
            else answer = (double)n1 / n2;
            double u_ans = double.Parse(user_ans.Text);
            u_ans = Math.Round(u_ans, 2);
            if (answer == u_ans || (double)answer == (double)u_ans)
            {
                right.Visibility = Visibility.Visible;
                wrong.Visibility = Visibility.Collapsed;
                count_right++; // סופר כמה תרגילים המשתמש צדק
                check.Visibility = Visibility.Collapsed;
                if (cou_wong >= 1)
                    count_right--;
                WhichTargil();
            }
            else
            {
                cou_wong++;
                wrong.Visibility = Visibility.Visible;
                user_ans.Text = "";
                check.Visibility = Visibility.Visible;
                if (cou_wong == 3)
                {
                    WONG_ans.Text = "התשובה היא" + answer.ToString();
                    WONG_ans.Visibility = Visibility.Visible;
                    WhichTargil();
                }
            }
            //סופר את מס התרגילים שנעשו
            
            if (count == 10) // בודק אם המשתמש פתר 10 תרגילים
                Grade();
        }
        // פותח את השקופית של הרמות
        private void ChoseLevel(object sender, RoutedEventArgs e)
        {
            opening.Visibility = Visibility.Collapsed;
            levels.Visibility = Visibility.Visible;
        }
        // קובע באיזו רמה המשתמש בחר
        int num_level = 0;
        private void Targil_Easy(object sender, RoutedEventArgs e)
        {
            if (levels.Visibility == Visibility.Visible)
            {
                levels.Visibility = Visibility.Collapsed;
                shelon.Visibility = Visibility.Visible;
            }

            int n1 = new Random().Next(1, 11);
            int n2 = new Random().Next(2, 11);
            int num_pula = new Random().Next(1, 5);

            num1.Text = n1.ToString();
            num2.Text = n2.ToString();
            if (num_pula == 1)
                peula.Text = "+";
            else if (num_pula == 2)
                peula.Text = "-";
            else if (num_pula == 3)
                peula.Text = "*";
            else
            {
                peula.Text = "/";
                if (n2 > n1)
                {
                    num1.Text = n2.ToString();
                    num2.Text = n1.ToString();
                }
            }

            check.Visibility = Visibility.Visible;
            next_etrgil.Visibility = Visibility.Collapsed;
            next_htrgil.Visibility = Visibility.Collapsed;
            CancelEverything();
        }

        private void Targil_Hard(object sender, RoutedEventArgs e)
        {
            if (levels.Visibility == Visibility.Visible)
            {
                levels.Visibility = Visibility.Collapsed;
                shelon.Visibility = Visibility.Visible;
                num_level = 1;
            }

            int n1 = new Random().Next(1, 101);
            int n2 = new Random().Next(2, 101);
            int num_pula = new Random().Next(1, 5);

            num1.Text = n1.ToString();
            num2.Text = n2.ToString();
            if (num_pula == 1)
                peula.Text = "+";
            else if (num_pula == 2)
                peula.Text = "-";
            else if (num_pula == 3)
            {
                peula.Text = "*";
                n2 = new Random().Next(1, 11);
                num2.Text = n2.ToString();
            }
            else
            {
                peula.Text = "/";
                n2 = new Random().Next(1, 11);
                num2.Text = n2.ToString();
            }

            check.Visibility = Visibility.Visible;
            next_etrgil.Visibility = Visibility.Collapsed;
            next_htrgil.Visibility = Visibility.Collapsed;
            CancelEverything();
        }
        // מוחק את התשובה של המשתמש ומעלים את המענה
        private void CancelEverything()
        {
            user_ans.Text = "";
            right.Visibility = Visibility.Collapsed;
            wrong.Visibility = Visibility.Collapsed;
            WONG_ans.Visibility = Visibility.Collapsed;
        }
        private void WhichTargil()
        {
            if (num_level == 0)
                next_etrgil.Visibility = Visibility.Visible;
            else if (num_level == 1)
                next_htrgil.Visibility = Visibility.Visible;
            count++;
            cou_wong = 0;
        }
        private void Grade()
        {
            int grade = count_right * 10;
            finle_gread.Visibility = Visibility.Visible;
            if (grade > 50)
                happy.Visibility = Visibility.Visible;
            else sad.Visibility = Visibility.Visible;

            idk.Text = grade.ToString() + "/100 הציון הסופי";
            shelon.Visibility = Visibility.Collapsed;
        }
    }
}
