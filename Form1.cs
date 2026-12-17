using System.Globalization;

namespace RegistroCalificaciones
{
    public partial class Form1 : Form
    {
        private readonly List<StudentRecord> students = new();
        private readonly ErrorProvider errorProvider;

        private TextBox txtMatricula = null!;
        private TextBox txtNombre = null!;
        private TextBox txtNota1 = null!;
        private TextBox txtNota2 = null!;
        private TextBox txtNota3 = null!;
        private Button btnRegistrar = null!;
        private Label lblResultado = null!;
        private Label lblTotal = null!;
        private Label lblAprobados = null!;
        private Label lblReprobados = null!;
        private Label lblPromedio = null!;
        private Label lblMayor = null!;
        private DataGridView gridEstudiantes = null!;

        private static readonly Color Blue = Color.FromArgb(39, 105, 190);
        private static readonly Color DarkBlue = Color.FromArgb(27, 67, 117);
        private static readonly Color LightBlue = Color.FromArgb(235, 244, 255);

        public Form1()
        {
            InitializeComponent();
            errorProvider = new ErrorProvider(components!)
            {
                BlinkStyle = ErrorBlinkStyle.NeverBlink,
                ContainerControl = this
            };
            BuildInterface();
            UpdateStatistics();
        }

        private void BuildInterface()
        {
            Text = "Registro de calificaciones";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 620);
            Size = new Size(1040, 720);
            BackColor = Color.FromArgb(244, 247, 252);
            Font = new Font("Segoe UI", 9F);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                ColumnCount = 1,
                RowCount = 5,
                BackColor = BackColor
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 242));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var heading = new Label
            {
                Text = "Registro de calificaciones",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                ForeColor = DarkBlue
            };
            root.Controls.Add(heading, 0, 0);

            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 10, 16, 10),
                BackColor = Color.FromArgb(235, 244, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 10)
            };
            root.Controls.Add(card, 0, 1);
            BuildEntryCard(card);

            var summary = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(2, 4, 0, 0),
                BackColor = BackColor
            };
            lblTotal = CreateInlineStatistic("Estudiantes: 0");
            lblAprobados = CreateInlineStatistic("Aprobados: 0");
            lblReprobados = CreateInlineStatistic("Reprobados: 0");
            lblPromedio = CreateInlineStatistic("Promedio del curso: —");
            lblMayor = CreateInlineStatistic("Promedio mayor: —");
            summary.Controls.AddRange(new Control[] { lblTotal, lblAprobados, lblReprobados, lblPromedio, lblMayor });
            root.Controls.Add(summary, 0, 2);

            var rosterTitle = CreateSectionTitle("Estudiantes registrados");
            rosterTitle.Margin = new Padding(2, 6, 0, 0);
            root.Controls.Add(rosterTitle, 0, 3);
            BuildRoster(root);
        }

        private void BuildEntryCard(Panel card)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = card.BackColor
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            card.Controls.Add(layout);

            layout.Controls.Add(CreateSectionTitle("Datos del estudiante"), 0, 0);

            var identity = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                BackColor = card.BackColor
            };
            identity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            identity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            txtMatricula = CreateTextBox();
            txtMatricula.MaxLength = 30;
            txtNombre = CreateTextBox();
            txtNombre.MaxLength = 80;
            identity.Controls.Add(CreateLabeledField("Matrícula", txtMatricula), 0, 0);
            identity.Controls.Add(CreateLabeledField("Nombre", txtNombre), 1, 0);
            layout.Controls.Add(identity, 0, 1);

            var grades = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty,
                BackColor = card.BackColor
            };
            for (var i = 0; i < 3; i++)
                grades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            txtNota1 = CreateTextBox();
            txtNota2 = CreateTextBox();
            txtNota3 = CreateTextBox();
            grades.Controls.Add(CreateLabeledField("Nota 1", txtNota1), 0, 0);
            grades.Controls.Add(CreateLabeledField("Nota 2", txtNota2), 1, 0);
            grades.Controls.Add(CreateLabeledField("Nota 3", txtNota3), 2, 0);
            layout.Controls.Add(grades, 0, 2);

            lblResultado = new Label
            {
                Text = "Promedio: —     Estado: pendiente",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = DarkBlue
            };
            layout.Controls.Add(lblResultado, 0, 3);

            var buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 4, 0, 0),
                BackColor = card.BackColor
            };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = Padding.Empty,
                BackColor = card.BackColor
            };
            btnRegistrar = CreateButton("Registrar", Blue, Color.White);
            btnRegistrar.Size = new Size(100, 36);
            btnRegistrar.Dock = DockStyle.None;
            btnRegistrar.Click += RegisterStudent;
            var btnNuevo = CreateButton("Nuevo", Color.White, DarkBlue);
            btnNuevo.Size = new Size(100, 36);
            btnNuevo.Dock = DockStyle.None;
            btnNuevo.Click += (_, _) => ClearFields();
            var btnResumen = CreateButton("Resumen", Color.White, DarkBlue);
            btnResumen.Size = new Size(110, 36);
            btnResumen.Dock = DockStyle.None;
            btnResumen.Click += ShowSummary;
            actions.Controls.AddRange(new Control[] { btnRegistrar, btnNuevo, btnResumen });

            var btnSalir = CreateButton("Salir", Color.White, DarkBlue);
            btnSalir.Size = new Size(94, 36);
            btnSalir.Dock = DockStyle.None;
            btnSalir.Margin = Padding.Empty;
            btnSalir.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnSalir.Click += ExitApplication;
            buttons.Controls.Add(actions, 0, 0);
            buttons.Controls.Add(new Panel { Dock = DockStyle.Fill }, 1, 0);
            buttons.Controls.Add(btnSalir, 2, 0);
            layout.Controls.Add(buttons, 0, 4);
        }

        private void BuildRoster(TableLayoutPanel root)
        {
            gridEstudiantes = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(225, 232, 241),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36,
                RowTemplate = { Height = 32 },
                Margin = new Padding(0, 0, 0, 0)
            };
            gridEstudiantes.ColumnHeadersDefaultCellStyle.BackColor = LightBlue;
            gridEstudiantes.ColumnHeadersDefaultCellStyle.ForeColor = DarkBlue;
            gridEstudiantes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gridEstudiantes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(217, 234, 255);
            gridEstudiantes.DefaultCellStyle.SelectionForeColor = DarkBlue;
            gridEstudiantes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 254);
            gridEstudiantes.Columns.Add("Matricula", "Matrícula");
            gridEstudiantes.Columns.Add("Nombre", "Estudiante");
            gridEstudiantes.Columns.Add("Nota1", "Nota 1");
            gridEstudiantes.Columns.Add("Nota2", "Nota 2");
            gridEstudiantes.Columns.Add("Nota3", "Nota 3");
            gridEstudiantes.Columns.Add("Promedio", "Promedio");
            gridEstudiantes.Columns.Add("Estado", "Estado");
            gridEstudiantes.Columns[0].FillWeight = 85;
            gridEstudiantes.Columns[1].FillWeight = 150;
            for (var i = 2; i <= 4; i++)
                gridEstudiantes.Columns[i].FillWeight = 65;
            gridEstudiantes.Columns[5].FillWeight = 85;
            gridEstudiantes.Columns[6].FillWeight = 90;
            root.Controls.Add(gridEstudiantes, 0, 4);
        }

        private static Label CreateSectionTitle(string text) => new()
        {
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
            ForeColor = DarkBlue
        };

        private static TextBox CreateTextBox() => new()
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 3, 8, 0)
        };

        private static Label CreateInlineStatistic(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Margin = new Padding(0, 5, 16, 0),
            ForeColor = DarkBlue,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        };

        private static Control CreateLabeledField(string caption, TextBox textBox)
        {
            var field = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 3, 8, 0)
            };
            field.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            field.Controls.Add(new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(55, 65, 81),
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
            }, 0, 0);
            field.Controls.Add(textBox, 0, 1);
            return field;
        }

        private static Button CreateButton(string text, Color backColor, Color foreColor) => new()
        {
            Text = text,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = foreColor,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0),
            Height = 38,
            FlatAppearance = { BorderColor = Color.FromArgb(208, 218, 231), BorderSize = 1 }
        };

        private void RegisterStudent(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                MessageBox.Show(this, "Revisa los campos marcados e intenta de nuevo.", "Datos inválidos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var matricula = txtMatricula.Text.Trim();
            var nombre = txtNombre.Text.Trim();
            var nota1 = ParseGrade(txtNota1.Text);
            var nota2 = ParseGrade(txtNota2.Text);
            var nota3 = ParseGrade(txtNota3.Text);
            var promedio = (nota1 + nota2 + nota3) / 3m;
            var aprobado = promedio >= 70m;
            var student = new StudentRecord(matricula, nombre, nota1, nota2, nota3, promedio);
            students.Add(student);
            gridEstudiantes.Rows.Add(
                student.Matricula,
                student.Nombre,
                FormatNumber(student.Nota1),
                FormatNumber(student.Nota2),
                FormatNumber(student.Nota3),
                FormatNumber(student.Promedio),
                aprobado ? "Aprobado" : "Reprobado");

            lblResultado.Text = $"Promedio: {FormatNumber(promedio)}     Estado: {(aprobado ? "Aprobado" : "Reprobado")}";
            lblResultado.ForeColor = aprobado ? Color.FromArgb(25, 135, 84) : Color.FromArgb(190, 65, 55);
            btnRegistrar.Enabled = false;
            UpdateStatistics();

            if (!aprobado)
            {
                MessageBox.Show(this,
                    $"El promedio de {nombre} es {FormatNumber(promedio)}. El estudiante queda registrado como reprobado.",
                    "Promedio menor de 70", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidateInputs()
        {
            errorProvider.Clear();
            var valid = true;
            var matricula = txtMatricula.Text.Trim();
            var nombre = txtNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(matricula))
            {
                errorProvider.SetError(txtMatricula, "La matrícula es obligatoria.");
                valid = false;
            }
            else if (students.Any(student => string.Equals(student.Matricula, matricula, StringComparison.OrdinalIgnoreCase)))
            {
                errorProvider.SetError(txtMatricula, "Esta matrícula ya fue registrada.");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(nombre) || nombre.Any(character => !char.IsLetter(character) && !char.IsWhiteSpace(character)))
            {
                errorProvider.SetError(txtNombre, "Escribe un nombre usando solo letras y espacios.");
                valid = false;
            }

            ValidateGrade(txtNota1, "Nota 1", ref valid);
            ValidateGrade(txtNota2, "Nota 2", ref valid);
            ValidateGrade(txtNota3, "Nota 3", ref valid);
            return valid;
        }

        private void ValidateGrade(TextBox field, string caption, ref bool valid)
        {
            if (!decimal.TryParse(field.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var grade)
                || grade < 0m || grade > 100m)
            {
                errorProvider.SetError(field, $"{caption} debe ser un número entre 0 y 100.");
                valid = false;
            }
        }

        private static decimal ParseGrade(string text) =>
            decimal.Parse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture);

        private static string FormatNumber(decimal value) => value.ToString("0.00", CultureInfo.CurrentCulture);

        private void UpdateStatistics()
        {
            var approved = students.Count(student => student.Promedio >= 70m);
            var failed = students.Count - approved;
            lblTotal.Text = $"Estudiantes: {students.Count.ToString(CultureInfo.CurrentCulture)}";
            lblAprobados.Text = $"Aprobados: {approved.ToString(CultureInfo.CurrentCulture)}";
            lblReprobados.Text = $"Reprobados: {failed.ToString(CultureInfo.CurrentCulture)}";
            lblPromedio.Text = students.Count == 0
                ? "Promedio del curso: —"
                : $"Promedio del curso: {FormatNumber(students.Average(student => student.Promedio))}";
            lblMayor.Text = students.Count == 0
                ? "Mayor: —"
                : $"Mayor: {FormatNumber(students.Max(student => student.Promedio))}";
        }

        private void ClearFields()
        {
            errorProvider.Clear();
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            lblResultado.Text = "Promedio: —     Estado: pendiente";
            lblResultado.ForeColor = DarkBlue;
            btnRegistrar.Enabled = true;
            txtMatricula.Focus();
        }

        private void ShowSummary(object? sender, EventArgs e)
        {
            if (students.Count == 0)
            {
                MessageBox.Show(this, "Registra al menos un estudiante antes de solicitar el resumen.",
                    "Sin estudiantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var approved = students.Count(student => student.Promedio >= 70m);
            var failed = students.Count - approved;
            var average = students.Average(student => student.Promedio);
            var highest = students.Max(student => student.Promedio);
            var message = $"Estudiantes: {students.Count}\n" +
                          $"Aprobados: {approved}\n" +
                          $"Reprobados: {failed}\n" +
                          $"Promedio del curso: {FormatNumber(average)}\n" +
                          $"Promedio mayor: {FormatNumber(highest)}";
            MessageBox.Show(this, message, "Resumen del curso", MessageBoxButtons.OK,
                failed > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private void ExitApplication(object? sender, EventArgs e)
        {
            var answer = MessageBox.Show(this, "¿Deseas salir de la aplicación?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                Close();
        }

        private sealed record StudentRecord(
            string Matricula,
            string Nombre,
            decimal Nota1,
            decimal Nota2,
            decimal Nota3,
            decimal Promedio);
    }
}
