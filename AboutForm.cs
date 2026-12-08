namespace AircraftModule;

public sealed class AboutForm : Form
{
    private readonly RichTextBox _content = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        BorderStyle = BorderStyle.None,
        BackColor = Color.FromArgb(24, 27, 33),
        ForeColor = Color.FromArgb(230, 233, 238),
        Font = new Font("Segoe UI", 10F),
        DetectUrls = true,
        TabStop = false,
        ScrollBars = RichTextBoxScrollBars.Vertical
    };

    public AboutForm()
    {
        Text = "О программе";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(680, 590);
        BackColor = Color.FromArgb(24, 27, 33);
        ForeColor = Color.FromArgb(230, 233, 238);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(18)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(_content, 0, 0);

        var close = new Button
        {
            Text = "Закрыть",
            AutoSize = true,
            DialogResult = DialogResult.OK,
            Anchor = AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(45, 55, 70),
            ForeColor = Color.FromArgb(230, 233, 238),
            Margin = new Padding(0, 12, 0, 0)
        };
        close.FlatAppearance.BorderColor = Color.FromArgb(70, 80, 95);
        layout.Controls.Add(close, 0, 1);
        Controls.Add(layout);
        AcceptButton = close;

        BuildContent();
    }

    private void BuildContent()
    {
        Append("Программный модуль самолёты", bold: true, size: 15, after: 8);
        Append("Windows Forms, .NET 10, SQLite.", after: 16);

        Append("Запуск", bold: true, size: 12, after: 6);
        Append("1. Установите Visual Studio с workload .NET desktop development и .NET 10 SDK.", after: 4);
        Append("2. Откройте AircraftModule.csproj.", after: 4);
        Append("3. Восстановите NuGet-пакеты и запустите проект (F5).", after: 4);
        Append("4. При первом запуске aircraft.db автоматически создаётся рядом с приложением и заполняется начальными записями о самолётах.", after: 16);

        Append("Учётные записи", bold: true, size: 12, after: 6);
        AppendInline("Пользователь:", " логин user, пароль user. Доступны просмотр записей, подробная информация, поиск и сортировка. Изменение базы данных недоступно.", after: 8);
        AppendInline("Администратор:", " логин admin, пароль 1234. Доступны все функции пользователя, а также добавление, редактирование и удаление самолётов.", after: 16);

        Append("Сортировка", bold: true, size: 12, after: 6);
        Append("Сортировка доступна по названию, производителю, стране, типу, скорости, дальности, высоте, пассажировместимости и месту базирования; можно выбрать направление сортировки.", after: 16);
        _content.SelectionStart = 0;
        _content.SelectionLength = 0;
    }

    private void Append(string text, bool bold = false, float size = 10F, int after = 0)
    {
        _content.SelectionStart = _content.TextLength;
        _content.SelectionLength = 0;
        _content.SelectionFont = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
        _content.SelectionColor = Color.FromArgb(230, 233, 238);
        _content.AppendText(text + Environment.NewLine);
        _content.SelectionStart = _content.TextLength;
        _content.SelectionLength = 0;
        if (after > 0)
            _content.AppendText(Environment.NewLine);
    }

    private void AppendInline(string label, string value, int after = 0)
    {
        _content.SelectionStart = _content.TextLength;
        _content.SelectionLength = 0;
        _content.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        _content.SelectionColor = Color.FromArgb(230, 233, 238);
        _content.AppendText(label);
        _content.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        _content.AppendText(value + Environment.NewLine);
        if (after > 0)
            _content.AppendText(Environment.NewLine);
    }
}
