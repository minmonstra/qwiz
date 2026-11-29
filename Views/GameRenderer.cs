using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace qwiz
{
    /// <summary>
    /// Рисует состояние GameEngine на Canvas. Элементы создаются один раз и
    /// каждый кадр только переставляются, поэтому анимация получается плавной.
    /// Рендер ничего не меняет в логике игры — только читает её.
    /// </summary>
    public class GameRenderer
    {
        private static readonly SolidColorBrush QuestionFill = Hex("#3D2C8D");
        private static readonly SolidColorBrush QuestionBorder = Hex("#B9A9FF");
        private static readonly SolidColorBrush AnswerFill = Hex("#CFE2F3");
        private static readonly SolidColorBrush AnswerBorder = Hex("#3D85C6");
        private static readonly SolidColorBrush CorrectFill = Hex("#8CF29B");
        private static readonly SolidColorBrush CorrectBorder = Hex("#1E9E3A");
        private static readonly SolidColorBrush WrongFill = Hex("#FF8A8A");
        private static readonly SolidColorBrush WrongBorder = Hex("#C62828");
        private static readonly SolidColorBrush DarkBlue = Hex("#1F4E79");

        private readonly Canvas _canvas;
        private readonly BitmapImage _chickenBitmap = LoadBitmap("chicken.png");
        private readonly BitmapImage _eggBitmap = LoadBitmap("egg.png");

        private readonly Image _chickenImage;
        private readonly List<Image> _eggImages = new();
        private readonly Dictionary<FallingBlock, Border> _blockViews = new();
        private QuestionWave? _renderedWave;

        public GameRenderer(Canvas canvas)
        {
            _canvas = canvas;
            _chickenImage = CreateImage(_chickenBitmap);
            Panel.SetZIndex(_chickenImage, 20);
            _canvas.Children.Add(_chickenImage);
        }

        public void Render(GameEngine engine)
        {
            RenderWave(engine.CurrentWave);
            RenderChicken(engine.Chicken);
        }

        /// <summary>Убрать с холста всё, кроме курицы (при перезапуске игры).</summary>
        public void Clear()
        {
            ClearWave();
            foreach (Image egg in _eggImages)
                _canvas.Children.Remove(egg);
            _eggImages.Clear();
        }

        // ---------- курица и яйца ----------

        private void RenderChicken(Chicken chicken)
        {
            _chickenImage.Width = chicken.Width;
            _chickenImage.Height = chicken.Height;
            Canvas.SetLeft(_chickenImage, chicken.X);
            Canvas.SetTop(_chickenImage, chicken.Y);

            // после ошибки курица мигает
            bool faded = chicken.IsHurt && ((int)(chicken.HurtTime * 12) % 2 == 0);
            _chickenImage.Opacity = faded ? 0.35 : 1.0;

            SyncEggImages(chicken.EggCount);
            for (int i = 0; i < chicken.Eggs.Count; i++)
            {
                Egg egg = chicken.Eggs[i];
                Image image = _eggImages[i];

                double scale = egg.Scale;                     // «выскакивает» за 0.2 с
                double w = egg.Width * scale;
                double h = egg.Height * scale;
                image.Width = w;
                image.Height = h;
                Canvas.SetLeft(image, egg.X + (egg.Width - w) / 2);
                Canvas.SetTop(image, egg.Y + (egg.Height - h));
            }
        }

        private void SyncEggImages(int count)
        {
            while (_eggImages.Count < count)
            {
                Image image = CreateImage(_eggBitmap);
                Panel.SetZIndex(image, 15);
                _canvas.Children.Add(image);
                _eggImages.Add(image);
            }
            while (_eggImages.Count > count)
            {
                Image last = _eggImages[^1];
                _canvas.Children.Remove(last);
                _eggImages.RemoveAt(_eggImages.Count - 1);
            }
        }

        // ---------- вопрос и ответы ----------

        private void RenderWave(QuestionWave? wave)
        {
            if (!ReferenceEquals(wave, _renderedWave))
            {
                ClearWave();
                if (wave != null)
                    BuildWave(wave);
                _renderedWave = wave;
            }

            foreach (var pair in _blockViews)
            {
                FallingBlock block = pair.Key;
                Border view = pair.Value;
                Canvas.SetLeft(view, block.X);
                Canvas.SetTop(view, block.Y);

                if (block is AnswerBlock answer)
                    ApplyAnswerState(view, answer.State);
            }
        }

        private void BuildWave(QuestionWave wave)
        {
            CreateBlockView(wave.QuestionBlock, isQuestion: true);
            foreach (AnswerBlock answer in wave.Answers)
                CreateBlockView(answer, isQuestion: false);
        }

        private void ClearWave()
        {
            foreach (Border view in _blockViews.Values)
                _canvas.Children.Remove(view);
            _blockViews.Clear();
            _renderedWave = null;
        }

        private void CreateBlockView(FallingBlock block, bool isQuestion)
        {
            var text = new TextBlock
            {
                Text = block.Text,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Foreground = isQuestion ? Brushes.White : DarkBlue,
                FontSize = PickFontSize(block.Text, isQuestion)
            };

            var border = new Border
            {
                Width = block.Width,
                Height = block.Height,
                CornerRadius = new CornerRadius(14),
                BorderThickness = new Thickness(4),
                BorderBrush = isQuestion ? QuestionBorder : AnswerBorder,
                Background = isQuestion ? QuestionFill : AnswerFill,
                Padding = new Thickness(12, 6, 12, 6),
                Child = text
            };

            Panel.SetZIndex(border, 10);   // ниже курицы (20) и панели HUD (100)
            _canvas.Children.Add(border);
            _blockViews[block] = border;
        }

        private static void ApplyAnswerState(Border view, AnswerState state)
        {
            switch (state)
            {
                case AnswerState.Correct:
                    view.Background = CorrectFill;
                    view.BorderBrush = CorrectBorder;
                    break;
                case AnswerState.Wrong:
                    view.Background = WrongFill;
                    view.BorderBrush = WrongBorder;
                    break;
                default:
                    view.Background = AnswerFill;
                    view.BorderBrush = AnswerBorder;
                    break;
            }
        }

        /// <summary>Чем длиннее текст, тем мельче шрифт, чтобы влезал в блок.</summary>
        private static double PickFontSize(string text, bool isQuestion)
        {
            int length = text.Length;
            if (isQuestion)
                return length <= 50 ? 34 : length <= 90 ? 28 : 22;

            return length <= 20 ? 32 : length <= 40 ? 26 : length <= 70 ? 21 : 17;
        }

        // ---------- вспомогательное ----------

        private static Image CreateImage(BitmapImage source)
        {
            var image = new Image { Source = source, Stretch = Stretch.Fill, IsHitTestVisible = false };
            RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.Fant);
            return image;
        }

        private static BitmapImage LoadBitmap(string fileName)
        {
            var bitmap = new BitmapImage(new Uri($"pack://application:,,,/Assets/{fileName}", UriKind.Absolute));
            bitmap.Freeze();
            return bitmap;
        }

        private static SolidColorBrush Hex(string color)
        {
            var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(color)!;
            brush.Freeze();
            return brush;
        }
    }
}
