using Microsoft.Win32;
using System.Numerics;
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
using System.Windows.Threading;

namespace qwiz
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
    }
}

//        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
//        {
//            player = playerSaver.Load(savePath);
//            Closing += (s, ev) => playerSaver.Save(player, savePath);
//            if (!TryLoadEnemyTemplates(out templates))
//            {
//                Close();
//                return;
//            }

//            if (!SpawnNextEnemy())
//            {
//                MessageBox.Show("В файле нет противников. Создайте их в редакторе из Лабы 1.");
//                Close();
//                return;
//            }
//            controller = new CController(4.0, 0, new Size(Scene.Width, Scene.Height));
//            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
//            timer.Tick += Timer_Tick;
//            timer.Start();

//            UpdateUI();
//        }

//        private bool TryLoadEnemyTemplates(out CEnemyTemplateList templates)
//        {
//            templates = null;

//            OpenFileDialog dialog = new OpenFileDialog
//            {
//                Title = "Выберите файл enemies.json с шаблонами противников",
//                Filter = "JSON файлы (*.json)|*.json"
//            };

//            while (dialog.ShowDialog() == true)
//            {
//                try
//                {
//                    CEnemyTemplateList loaded = new CEnemyTemplateList();
//                    loaded.LoadFromJson(dialog.FileName);

//                    templates = loaded;
//                    jsonFolder = System.IO.Path.GetDirectoryName(dialog.FileName);
//                    return true;
//                }
//                catch (Exception)
//                {
//                    MessageBox.Show("Не удалось прочитать файл. Выберите enemies.json, сохранённый в редакторе.");
//                }
//            }

//            return false;   // пользователь закрыл диалог
//        }
//    }
//}