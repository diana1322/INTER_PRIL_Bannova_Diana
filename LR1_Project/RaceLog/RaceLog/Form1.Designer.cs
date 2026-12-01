namespace RaceLog;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblDriver = new Label();
        txtDriver = new TextBox();
        lblCar = new Label();
        cmbCar = new ComboBox();
        lblTrack = new Label();
        cmbTrack = new ComboBox();
        lblTime = new Label();
        txtTime = new TextBox();
        btnAdd = new Button();
        btnClear = new Button();
        btnDelete = new Button();
        lblResults = new Label();
        lstResults = new ListBox();
        lblStatus = new Label();
        SuspendLayout();

        // Form
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 520);
        MinimumSize = new Size(850, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Журнал заездов";
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        AcceptButton = btnAdd;

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 18);
        lblTitle.Text = "Журнал тренировочных заездов";

        lblDriver.AutoSize = true;
        lblDriver.Location = new Point(24, 68);
        lblDriver.Text = "Пилот";
        txtDriver.Location = new Point(24, 92);
        txtDriver.Name = "txtDriver";
        txtDriver.Size = new Size(250, 27);
        txtDriver.TabIndex = 0;

        lblCar.AutoSize = true;
        lblCar.Location = new Point(24, 137);
        lblCar.Text = "Автомобиль";
        cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCar.Items.AddRange(new object[] { "Street", "Sport", "Prototype" });
        cmbCar.Location = new Point(24, 161);
        cmbCar.Name = "cmbCar";
        cmbCar.Size = new Size(250, 28);
        cmbCar.TabIndex = 1;

        lblTrack.AutoSize = true;
        lblTrack.Location = new Point(24, 206);
        lblTrack.Text = "Трасса";
        cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrack.Items.AddRange(new object[] { "Учебный овал", "Городское кольцо", "Спринт" });
        cmbTrack.Location = new Point(24, 230);
        cmbTrack.Name = "cmbTrack";
        cmbTrack.Size = new Size(250, 28);
        cmbTrack.TabIndex = 2;

        lblTime.AutoSize = true;
        lblTime.Location = new Point(24, 275);
        lblTime.Text = "Время круга, с";
        txtTime.Location = new Point(24, 299);
        txtTime.Name = "txtTime";
        txtTime.Size = new Size(250, 27);
        txtTime.TabIndex = 3;

        btnAdd.Location = new Point(24, 352);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(120, 38);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;

        btnClear.Location = new Point(154, 352);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(120, 38);
        btnClear.TabIndex = 5;
        btnClear.Text = "Очистить поля";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;

        lblResults.AutoSize = true;
        lblResults.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResults.Location = new Point(304, 68);
        lblResults.Text = "Результаты заездов";

        lstResults.FormattingEnabled = true;
        lstResults.HorizontalScrollbar = true;
        lstResults.ItemHeight = 20;
        lstResults.Location = new Point(304, 92);
        lstResults.Name = "lstResults";
        lstResults.SelectionMode = SelectionMode.One;
        lstResults.Size = new Size(652, 284);
        lstResults.TabIndex = 6;

        btnDelete.Location = new Point(304, 392);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(190, 38);
        btnDelete.TabIndex = 7;
        btnDelete.Text = "Удалить выбранную";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;

        lblStatus.AutoEllipsis = true;
        lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Location = new Point(24, 448);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(932, 42);
        lblStatus.TabIndex = 8;
        lblStatus.Text = "Введите данные нового заезда";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;

        Controls.AddRange(new Control[] {
            lblTitle, lblDriver, txtDriver, lblCar, cmbCar, lblTrack, cmbTrack,
            lblTime, txtTime, btnAdd, btnClear, lblResults, lstResults,
            btnDelete, lblStatus
        });
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblDriver;
    private TextBox txtDriver;
    private Label lblCar;
    private ComboBox cmbCar;
    private Label lblTrack;
    private ComboBox cmbTrack;
    private Label lblTime;
    private TextBox txtTime;
    private Button btnAdd;
    private Button btnClear;
    private Button btnDelete;
    private Label lblResults;
    private ListBox lstResults;
    private Label lblStatus;
}
