using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HotelSim
{
    // Одно окно с тремя экранами: параметры, моделирование, итоги.
    // Элементы создаются кодом, без конструктора форм.
    public class MainForm : Form
    {
        // Границы по условию задачи: 20 <= K <= 30, 12 <= M <= 30
        private const int MinK = 20;
        private const int MaxK = 30;
        private const int MinDays = 12;
        private const int MaxDays = 30;

        // Типы номеров и цены за сутки
        private static readonly RoomTypes[] AllTypes =
            { RoomTypes.Single, RoomTypes.Double, RoomTypes.Lux, RoomTypes.DoubleLux, RoomTypes.President };
        private static readonly double[] Prices = { 100, 150, 200, 250, 500 };

        // Цвета плиток номеров
        private readonly Color _freeColor = Color.White;
        private readonly Color _busyColor = Color.FromArgb(31, 78, 140);
        private readonly Color _bookedColor = Color.FromArgb(242, 201, 76);

        // Три экрана
        private Panel _settingsPanel;
        private Panel _simPanel;
        private Panel _resultPanel;

        // Экран 1: параметры
        private NumericUpDown _kBox;
        private NumericUpDown _daysBox;
        private NumericUpDown _stepBox;
        private NumericUpDown _minIntervalBox;
        private NumericUpDown _maxIntervalBox;
        private NumericUpDown _minStayBox;
        private NumericUpDown _maxStayBox;
        private NumericUpDown _aheadBox;
        private Label _distLabel;

        // Экран 2: моделирование
        private Label _timeLabel;
        private Label _occupiedLabel;
        private Label _progressLabel;
        private FlowLayoutPanel _roomsPanel;
        private ListBox _logBox;
        private Button _pauseButton;
        private Button _resultsButton;

        // Экран 3: итоги
        private Label _resultSubtitle;
        private Label _loadLabel;
        private Label _summaryLabel;

        // Моделирование
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();
        private readonly List<Label> _tiles = new List<Label>();
        private Simulation _sim;
        private Hotel _hotel;
        private Statistics _stats;
        private int _days;

        public MainForm()
        {
            Text = "Гостиница: моделирование заселения";
            ClientSize = new Size(960, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10f);
            BackColor = Color.FromArgb(240, 240, 240);

            // один тик таймера = один шаг моделирования
            _timer.Interval = 50;
            _timer.Tick += OnTick;

            BuildSettingsPanel();
            BuildSimPanel();
            BuildResultPanel();

            UpdateDistribution();
            ShowPanel(_settingsPanel);
        }

        // Экран 1: параметры

        private void BuildSettingsPanel()
        {
            _settingsPanel = NewScreen();

            Label title = AddLabel(_settingsPanel, "Параметры моделирования", 30, 25, 600, 36);
            title.Font = new Font("Segoe UI", 16f, FontStyle.Bold);

            // левая колонка: гостиница и время
            Label leftTitle = AddLabel(_settingsPanel, "Гостиница и время", 30, 85, 400, 30);
            leftTitle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

            AddLabel(_settingsPanel, "Количество номеров K (" + MinK + "–" + MaxK + ")", 30, 125, 250, 30);
            _kBox = AddNumber(_settingsPanel, MinK, MaxK, 25, 290, 123);
            _kBox.ValueChanged += (s, e) => UpdateDistribution();

            AddLabel(_settingsPanel, "Дней моделирования M (" + MinDays + "–" + MaxDays + ")", 30, 170, 250, 30);
            _daysBox = AddNumber(_settingsPanel, MinDays, MaxDays, 15, 290, 168);

            AddLabel(_settingsPanel, "Шаг модели, часов", 30, 215, 250, 30);
            _stepBox = AddNumber(_settingsPanel, 1, 12, 3, 290, 213);

            AddLabel(_settingsPanel, "Номера по категориям (считаются из K):", 30, 265, 400, 28);
            _distLabel = AddLabel(_settingsPanel, "", 30, 295, 400, 120);
            _distLabel.TextAlign = ContentAlignment.TopLeft;

            // правая колонка: случайные заявки
            Label rightTitle = AddLabel(_settingsPanel, "Заявки (случайные величины)", 470, 85, 450, 30);
            rightTitle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

            AddLabel(_settingsPanel, "Интервал между заявками: от, часов", 470, 125, 330, 30);
            _minIntervalBox = AddNumber(_settingsPanel, 1, 48, 1, 810, 123);

            AddLabel(_settingsPanel, "Интервал между заявками: до, часов", 470, 170, 330, 30);
            _maxIntervalBox = AddNumber(_settingsPanel, 1, 48, 5, 810, 168);

            AddLabel(_settingsPanel, "Срок проживания: от, суток", 470, 215, 330, 30);
            _minStayBox = AddNumber(_settingsPanel, 1, 30, 1, 810, 213);

            AddLabel(_settingsPanel, "Срок проживания: до, суток", 470, 260, 330, 30);
            _maxStayBox = AddNumber(_settingsPanel, 1, 30, 5, 810, 258);

            AddLabel(_settingsPanel, "Бронь заранее: не больше, суток", 470, 305, 330, 30);
            _aheadBox = AddNumber(_settingsPanel, 1, 30, 5, 810, 303);

            Button start = AddButton(_settingsPanel, "Запустить моделирование", 30, 500, 260, 48, true);
            start.Click += (s, e) => StartSimulation();
        }

        // Экран 2: моделирование

        private void BuildSimPanel()
        {
            _simPanel = NewScreen();

            _timeLabel = AddLabel(_simPanel, "", 20, 12, 330, 36);
            _timeLabel.Font = new Font("Segoe UI", 14f, FontStyle.Bold);

            _occupiedLabel = AddLabel(_simPanel, "", 360, 12, 260, 36);

            _progressLabel = AddLabel(_simPanel, "", 630, 12, 310, 36);
            _progressLabel.TextAlign = ContentAlignment.MiddleRight;

            _roomsPanel = new FlowLayoutPanel();
            _roomsPanel.Location = new Point(20, 60);
            _roomsPanel.Size = new Size(520, 440);
            _roomsPanel.AutoScroll = true;
            _roomsPanel.BorderStyle = BorderStyle.FixedSingle;
            _roomsPanel.BackColor = Color.White;
            _simPanel.Controls.Add(_roomsPanel);

            _logBox = new ListBox();
            _logBox.Location = new Point(555, 60);
            _logBox.Size = new Size(385, 440);
            _logBox.HorizontalScrollbar = true;
            _logBox.Font = new Font("Segoe UI", 9f);
            _simPanel.Controls.Add(_logBox);

            // что значат цвета плиток
            AddLegend("Свободен", _freeColor, Color.Black, 20, 520, 90);
            AddLegend("Занят", _busyColor, Color.White, 120, 520, 70);
            AddLegend("Есть бронь впереди", _bookedColor, Color.Black, 200, 520, 160);

            _pauseButton = AddButton(_simPanel, "Пауза", 660, 540, 130, 44, false);
            _pauseButton.Click += OnPauseClick;

            _resultsButton = AddButton(_simPanel, "Показать итоги", 800, 540, 140, 44, false);
            _resultsButton.Click += (s, e) =>
            {
                ShowResults();
                ShowPanel(_resultPanel);
            };
        }

        // Экран 3: итоги

        private void BuildResultPanel()
        {
            _resultPanel = NewScreen();

            Label title = AddLabel(_resultPanel, "Итоги моделирования", 30, 25, 600, 36);
            title.Font = new Font("Segoe UI", 16f, FontStyle.Bold);

            _resultSubtitle = AddLabel(_resultPanel, "", 30, 62, 890, 26);
            _resultSubtitle.ForeColor = Color.FromArgb(90, 90, 90);

            GroupBox loadBox = new GroupBox();
            loadBox.Text = "Загрузка по категориям";
            loadBox.Location = new Point(20, 100);
            loadBox.Size = new Size(540, 380);
            _resultPanel.Controls.Add(loadBox);

            _loadLabel = AddLabel(loadBox, "", 15, 35, 510, 330);
            _loadLabel.Font = new Font("Segoe UI", 11f);
            _loadLabel.TextAlign = ContentAlignment.TopLeft;

            GroupBox summaryBox = new GroupBox();
            summaryBox.Text = "Заявки и выручка";
            summaryBox.Location = new Point(580, 100);
            summaryBox.Size = new Size(360, 380);
            _resultPanel.Controls.Add(summaryBox);

            _summaryLabel = AddLabel(summaryBox, "", 15, 35, 330, 330);
            _summaryLabel.Font = new Font("Segoe UI", 11f);
            _summaryLabel.TextAlign = ContentAlignment.TopLeft;

            Button again = AddButton(_resultPanel, "Новая симуляция", 750, 540, 190, 48, true);
            again.Click += (s, e) => ShowPanel(_settingsPanel);
        }

        // Запуск и ход моделирования
        private void StartSimulation()
        {
            if (_minIntervalBox.Value > _maxIntervalBox.Value)
            {
                MessageBox.Show("Интервал между заявками: значение «от» не может быть больше «до».");
                return;
            }
            if (_minStayBox.Value > _maxStayBox.Value)
            {
                MessageBox.Show("Срок проживания: значение «от» не может быть больше «до».");
                return;
            }

            int k = (int)_kBox.Value;
            _days = (int)_daysBox.Value;

            var p = new SimulationParams
            {
                K = k,
                Days = _days,
                StepHours = (int)_stepBox.Value,
                MinIntervalHours = (int)_minIntervalBox.Value,
                MaxIntervalHours = (int)_maxIntervalBox.Value,
                MinStayDays = (int)_minStayBox.Value,
                MaxStayDays = (int)_maxStayBox.Value,
                MaxBookingAheadDays = (int)_aheadBox.Value
            };

            _logBox.Items.Clear();
            ILogger logger = new FormLogger(_logBox);

            // по условию: нет нужного номера - селим в более комфортный
            _hotel = new Hotel(new UpgradeStrategy());
            CreateRooms(_hotel, k);
            _stats = new Statistics();
            _sim = new Simulation(_hotel, new RequestGenerator(p), _stats, logger, p);

            BuildRoomTiles();

            _pauseButton.Text = "Пауза";
            _pauseButton.Enabled = true;
            _resultsButton.Enabled = false;

            ShowPanel(_simPanel);

            _sim.Start();
            RefreshView();
            _timer.Start();
        }

        private void OnTick(object sender, EventArgs e)
        {
            _sim.Step();
            RefreshView();

            if (_sim.IsFinished)
            {
                _timer.Stop();
                _sim.Finish();
                _pauseButton.Enabled = false;
                _resultsButton.Enabled = true;
            }
        }

        private void OnPauseClick(object sender, EventArgs e)
        {
            if (_timer.Enabled)
            {
                _timer.Stop();
                _pauseButton.Text = "Продолжить";
            }
            else
            {
                _timer.Start();
                _pauseButton.Text = "Пауза";
            }
        }

        // Обновить время, процент выполнения и цвета плиток
        private void RefreshView()
        {
            int hour = Math.Min(_sim.CurrentHour, _sim.MaxHour - 1);
            int percent = Math.Min(100, _sim.CurrentHour * 100 / _sim.MaxHour);

            _timeLabel.Text = $"День {hour / 24 + 1} из {_days},  {hour % 24:D2}:00";
            _progressLabel.Text = "Выполнено: " + percent + "%";

            int occupied = 0;
            foreach (Label tile in _tiles)
            {
                Room room = (Room)tile.Tag;

                bool bookedAhead = false;
                foreach (Reservation r in room.Reservations)
                {
                    if (r.StartHour > hour) bookedAhead = true;
                }

                if (room.GetCurrent(hour) != null)
                {
                    occupied++;
                    tile.BackColor = _busyColor;
                    tile.ForeColor = Color.White;
                }
                else if (bookedAhead)
                {
                    tile.BackColor = _bookedColor;
                    tile.ForeColor = Color.Black;
                }
                else
                {
                    tile.BackColor = _freeColor;
                    tile.ForeColor = Color.Black;
                }
            }

            _occupiedLabel.Text = "Занято номеров: " + occupied + " из " + _hotel.Rooms.Count;
        }

        // Плитки номеров, по категориям
        private void BuildRoomTiles()
        {
            _roomsPanel.Controls.Clear();
            _tiles.Clear();

            foreach (RoomTypes type in AllTypes)
            {
                // подпись категории на всю ширину, после неё перенос строки
                Label caption = new Label();
                caption.Text = type.Title();
                caption.AutoSize = false;
                caption.Size = new Size(_roomsPanel.ClientSize.Width - 30, 24);
                caption.Margin = new Padding(3, 8, 3, 0);
                _roomsPanel.Controls.Add(caption);
                _roomsPanel.SetFlowBreak(caption, true);

                foreach (Room room in _hotel.Rooms)
                {
                    if (room.Type != type) continue;

                    Label tile = new Label();
                    tile.Text = room.Id.ToString();
                    tile.Tag = room;
                    tile.AutoSize = false;
                    tile.Size = new Size(48, 36);
                    tile.Margin = new Padding(3);
                    tile.TextAlign = ContentAlignment.MiddleCenter;
                    tile.BorderStyle = BorderStyle.FixedSingle;
                    _roomsPanel.Controls.Add(tile);
                    _tiles.Add(tile);
                }
            }
        }

        // Итоги
        private void ShowResults()
        {
            _resultSubtitle.Text = _days + " дн., номеров: " + _hotel.Rooms.Count;

            string nl = Environment.NewLine;

            string load = "";
            foreach (RoomTypes t in AllTypes)
            {
                load += t.Title() + ": " + _stats.GetLoad(t).ToString("F1") + "%" + nl + nl;
            }
            load += "Загрузка гостиницы в целом: " + _stats.TotalLoad.ToString("F1") + "%";
            _loadLabel.Text = load;

            _summaryLabel.Text =
                "Всего заявок: " + _stats.TotalRequests + nl + nl +
                "Принято: " + _stats.AcceptedRequests + nl + nl +
                "Отклонено: " + _stats.RejectedRequests + nl + nl +
                "Выписано счетов: " + _stats.TotalBills + nl + nl +
                "Выручка: " + _stats.TotalRevenue.ToString("F2") + " руб.";
        }

        // Номера гостиницы
        private static int[] GetCounts(int k)
        {
            int single = (int)(k * 0.3);
            int dbl = (int)(k * 0.3);
            int lux = (int)(k * 0.2);
            int doubleLux = (int)(k * 0.15);
            int president = k - single - dbl - lux - doubleLux;
            return new int[] { single, dbl, lux, doubleLux, president };
        }

        private static void CreateRooms(Hotel hotel, int k)
        {
            int[] counts = GetCounts(k);
            int id = 1;
            for (int t = 0; t < AllTypes.Length; t++)
            {
                for (int i = 0; i < counts[t]; i++)
                {
                    hotel.AddRoom(new Room(id, AllTypes[t], Prices[t]));
                    id++;
                }
            }
        }

        private void UpdateDistribution()
        {
            int[] counts = GetCounts((int)_kBox.Value);
            string[] parts = new string[AllTypes.Length];
            for (int i = 0; i < AllTypes.Length; i++)
            {
                parts[i] = AllTypes[i].Title() + ": " + counts[i];
            }
            _distLabel.Text = string.Join(Environment.NewLine, parts);
        }

        // Помощники для создания элементов
        private void ShowPanel(Panel panel)
        {
            _settingsPanel.Visible = (panel == _settingsPanel);
            _simPanel.Visible = (panel == _simPanel);
            _resultPanel.Visible = (panel == _resultPanel);
        }

        private Panel NewScreen()
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Fill;
            Controls.Add(p);
            return p;
        }

        private Label AddLabel(Control parent, string text, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = false;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(l);
            return l;
        }

        private NumericUpDown AddNumber(Control parent, int min, int max, int value, int x, int y)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = min;
            n.Maximum = max;
            n.Value = value;
            n.Location = new Point(x, y);
            n.Width = 80;
            parent.Controls.Add(n);
            return n;
        }

        private Button AddButton(Control parent, string text, int x, int y, int w, int h, bool primary)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            if (primary)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = _busyColor;
                b.ForeColor = Color.White;
            }
            parent.Controls.Add(b);
            return b;
        }

        private void AddLegend(string text, Color back, Color fore, int x, int y, int w)
        {
            Label l = AddLabel(_simPanel, text, x, y, w, 26);
            l.BackColor = back;
            l.ForeColor = fore;
            l.BorderStyle = BorderStyle.FixedSingle;
            l.TextAlign = ContentAlignment.MiddleCenter;
        }
    }
}
