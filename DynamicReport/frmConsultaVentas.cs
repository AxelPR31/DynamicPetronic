using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using Exactus.Tools.Conexion;

namespace DynamicReport;

public class frmConsultaVentas : Form
{
	private DataSet ds;

	private Conexion cnxProxy;

	private IContainer components = null;

	private CheckBox checkBox1;

	protected GridControl gridControl1;

	private GridView gridView1;

	private GroupBox groupBox1;

	private ComboBox cmbReporte;

	private Label label3;

	private Label label2;

	private Label label1;

	private DateTimePicker desde;

	private CheckBox chkHorizontal;

	private CheckBox chkConsolidado;

	private ComboBox comboBox2;

	private Label label4;

	private DateTimePicker hasta;

	private Button button1;

	private Button button2;

	private Button button3;

	private Button button4;

	private Button button5;

	private Button button6;

	private Label label5;

	private TextBox txtTitulo;

	private OpenFileDialog openFileDialog1;

	private SaveFileDialog saveFileDialog1;

	public frmConsultaVentas()
	{
		InitializeComponent();
	}

	public frmConsultaVentas(Conexion conexion)
	{
		InitializeComponent();
		cnxProxy = conexion;
	}

	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox1.Checked)
		{
			gridView1.ColumnsCustomization();
		}
		else
		{
			gridView1.DestroyCustomization();
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (((BaseView)gridView1).DataRowCount - 1 > 0 && (int)((CommonDialog)openFileDialog1).ShowDialog() == 1)
		{
			((BaseView)gridView1).RestoreLayoutFromXml(((FileDialog)openFileDialog1).FileName);
			((Control)txtTitulo).Text = Path.GetFileNameWithoutExtension(((FileDialog)openFileDialog1).FileName);
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		((FileDialog)saveFileDialog1).Filter = "(*.xml)|*.xml";
		((FileDialog)saveFileDialog1).DefaultExt = "*.xml";
		if ((int)((CommonDialog)saveFileDialog1).ShowDialog() == 1)
		{
			((BaseView)gridView1).SaveLayoutToXml(((FileDialog)saveFileDialog1).FileName);
		}
	}

	private void button4_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void button6_Click(object sender, EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		if (((ListControl)cmbReporte).SelectedIndex < 0)
		{
			MessageBox.Show("Complete la informacion", "");
			return;
		}
		bool flag = false;
		if (((BaseView)gridView1).DataRowCount - 1 >= 0)
		{
			((BaseView)gridView1).SaveLayoutToXml(Application.StartupPath + "\\TempLayout.xml");
			flag = true;
		}
		ParameterList val = new ParameterList();
		val.Add("@P1", (object)new DateTime(desde.Value.Year, desde.Value.Month, desde.Value.Day, 0, 0, 0));
		val.Add("@P2", (object)new DateTime(hasta.Value.Year, hasta.Value.Month, hasta.Value.Day, 23, 59, 59));
		val.Add("@P3", ((ListControl)cmbReporte).SelectedValue);
		gridControl1.DataSource = cnxProxy.ExecuteDatatable($"EXEC {cnxProxy.CompaniaActual}.ReporteDinamico @P1, @P2, @P3", val);
		ds.Tables.Clear();
		ds.Tables.Add(((DataTable)gridControl1.DataSource).Clone());
		((BaseView)gridView1).PopulateColumns();
		GridView val2 = gridView1;
		FormatoGrid();
		gridView1 = val2;
		int num = ((CollectionBase)(object)((ColumnView)gridView1).Columns).Count - 1;
		if (((ListControl)cmbReporte).SelectedIndex == 17)
		{
			decimal num2 = 0m;
			for (int i = 0; i < ((BaseView)gridView1).RowCount; i++)
			{
				DataRow dataRow = ((ColumnView)gridView1).GetDataRow(i);
				num2 += Convert.ToDecimal(dataRow["Porcentaje"]);
				dataRow["Total"] = num2;
				((ColumnView)gridView1).Columns["Total"].Visible = false;
			}
			((ColumnView)gridView1).Columns["Total"].FilterInfo = new ColumnFilterInfo((ColumnFilterType)1, (object)null, "[Total] < .8");
		}
		for (int i = 0; i <= num; i++)
		{
			if (((ColumnView)gridView1).Columns[i].ColumnType.FullName == "System.Double" || ((ColumnView)gridView1).Columns[i].ColumnType.FullName == "System.Decimal")
			{
				((ColumnView)gridView1).Columns[i].DisplayFormat.FormatType = (FormatType)1;
				((ColumnView)gridView1).Columns[i].DisplayFormat.FormatString = "{0:n2}";
				((AppearanceObject)((ColumnView)gridView1).Columns[i].AppearanceCell).TextOptions.HAlignment = (HorzAlignment)2;
			}
			if (i >= 8)
			{
				((ColumnView)gridView1).Columns[i].Visible = false;
			}
		}
		if (flag)
		{
			((BaseView)gridView1).RestoreLayoutFromXml(Application.StartupPath + "\\TempLayout.xml");
		}
	}

	private void FormatoGrid()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		int num = ((CollectionBase)(object)((ColumnView)gridView1).Columns).Count - 1;
		for (int i = 0; i <= num; i++)
		{
			((ColumnView)gridView1).Columns[i].AppearanceHeader.TextOptions.HAlignment = (HorzAlignment)2;
			((ColumnView)gridView1).Columns[i].AppearanceHeader.TextOptions.WordWrap = (WordWrap)2;
			((ColumnView)gridView1).Columns[i].AppearanceHeader.Font = new Font("Tahoma", 8f, (FontStyle)1);
		}
	}

	private void FillDatasetFromGrid()
	{
		for (int i = 0; i < ((BaseView)gridView1).RowCount; i++)
		{
			int visibleRowHandle = ((ColumnView)gridView1).GetVisibleRowHandle(i);
			if (!gridView1.IsGroupRow(visibleRowHandle))
			{
				DataRow dataRow = ((ColumnView)gridView1).GetDataRow(visibleRowHandle);
				ds.Tables[0].Rows.Add(dataRow.ItemArray);
			}
		}
	}

	private void button5_Click(object sender, EventArgs e)
	{
		if (((BaseView)gridView1).DataRowCount - 1 >= 0)
		{
			ds.Tables[0].Clear();
			gridView1.ExpandAllGroups();
			FillDatasetFromGrid();
			xrDinamico xrDinamico2 = new xrDinamico(ds, gridView1, chkConsolidado.Checked, chkHorizontal.Checked);
			if (File.Exists($"{Application.StartupPath}\\logo.jpg"))
			{
				xrDinamico2.logo.ImageUrl = $"{Application.StartupPath}\\logo.jpg";
			}
			if (((Control)txtTitulo).Text.Trim().Length > 0)
			{
				((XRControl)xrDinamico2.titulo).Text = ((Control)txtTitulo).Text;
			}
			else
			{
				((XRControl)xrDinamico2.titulo).Text = ((DataRowView)cmbReporte.SelectedItem).Row[1].ToString();
			}
			((XRControl)xrDinamico2.fecha).Text = $"PERIODO DEL : {desde.Value:dd/MM/yyyy} AL {hasta.Value:dd/MM/yyyy}";
			((XtraReport)xrDinamico2).ShowPreview();
		}
	}

	private void frmConsultaVentas_Load(object sender, EventArgs e)
	{
		cmbReporte.DataSource = cnxProxy.ExecuteDatatable($"select id,descripcion from {cnxProxy.CompaniaActual}.reportes");
		((ListControl)cmbReporte).ValueMember = "id";
		((ListControl)cmbReporte).DisplayMember = "descripcion";
		desde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
		hasta.Value = desde.Value.AddMonths(1).AddDays(-1.0);
		((ListControl)comboBox2).SelectedIndex = 0;
		try
		{
			ds = new DataSet();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
		}
	}

	private void gridView1_HideCustomizationForm(object sender, EventArgs e)
	{
		checkBox1.Checked = false;
	}

	private void button3_Click(object sender, EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		((FileDialog)saveFileDialog1).Filter = "(*.xls)|*.xls";
		((FileDialog)saveFileDialog1).DefaultExt = "*.xls";
		if ((int)((CommonDialog)saveFileDialog1).ShowDialog() == 1)
		{
			((BaseView)gridView1).ExportToXls(((FileDialog)saveFileDialog1).FileName);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		checkBox1 = new CheckBox();
		gridControl1 = new GridControl();
		gridView1 = new GridView();
		groupBox1 = new GroupBox();
		chkHorizontal = new CheckBox();
		chkConsolidado = new CheckBox();
		comboBox2 = new ComboBox();
		label4 = new Label();
		hasta = new DateTimePicker();
		desde = new DateTimePicker();
		cmbReporte = new ComboBox();
		label3 = new Label();
		label2 = new Label();
		label1 = new Label();
		button1 = new Button();
		button2 = new Button();
		button3 = new Button();
		button4 = new Button();
		button5 = new Button();
		button6 = new Button();
		label5 = new Label();
		txtTitulo = new TextBox();
		openFileDialog1 = new OpenFileDialog();
		saveFileDialog1 = new SaveFileDialog();
		((ISupportInitialize)gridControl1).BeginInit();
		((ISupportInitialize)gridView1).BeginInit();
		((Control)groupBox1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)checkBox1).Anchor = (AnchorStyles)6;
		((Control)checkBox1).AutoSize = true;
		((Control)checkBox1).Location = new Point(12, 451);
		((Control)checkBox1).Name = "checkBox1";
		((Control)checkBox1).Size = new Size(92, 17);
		((Control)checkBox1).TabIndex = 0;
		((Control)checkBox1).Text = "Mostrar Datos";
		((ButtonBase)checkBox1).UseVisualStyleBackColor = true;
		checkBox1.CheckedChanged += checkBox1_CheckedChanged;
		((Control)gridControl1).Anchor = (AnchorStyles)15;
		((Control)gridControl1).Location = new Point(12, 172);
		gridControl1.MainView = (BaseView)(object)gridView1;
		((Control)gridControl1).Name = "gridControl1";
		((Control)gridControl1).Size = new Size(844, 258);
		((Control)gridControl1).TabIndex = 3;
		gridControl1.ViewCollection.AddRange((BaseView[])(object)new BaseView[1] { (BaseView)gridView1 });
		((BaseView)gridView1).GridControl = gridControl1;
		gridView1.HorzScrollVisibility = (ScrollVisibility)1;
		((BaseView)gridView1).Name = "gridView1";
		((ColumnViewOptionsBehavior)gridView1.OptionsBehavior).Editable = false;
		gridView1.OptionsSelection.InvertSelection = true;
		gridView1.OptionsView.ShowAutoFilterRow = true;
		gridView1.OptionsView.ShowFooter = true;
		((BaseView)gridView1).PaintStyleName = "MixedXP";
		gridView1.VertScrollVisibility = (ScrollVisibility)1;
		gridView1.HideCustomizationForm += gridView1_HideCustomizationForm;
		((Control)groupBox1).Controls.Add((Control)(object)chkHorizontal);
		((Control)groupBox1).Controls.Add((Control)(object)chkConsolidado);
		((Control)groupBox1).Controls.Add((Control)(object)comboBox2);
		((Control)groupBox1).Controls.Add((Control)(object)label4);
		((Control)groupBox1).Controls.Add((Control)(object)hasta);
		((Control)groupBox1).Controls.Add((Control)(object)desde);
		((Control)groupBox1).Controls.Add((Control)(object)cmbReporte);
		((Control)groupBox1).Controls.Add((Control)(object)label3);
		((Control)groupBox1).Controls.Add((Control)(object)label2);
		((Control)groupBox1).Controls.Add((Control)(object)label1);
		((Control)groupBox1).Location = new Point(12, 12);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(435, 115);
		((Control)groupBox1).TabIndex = 4;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "Opciones de Reporte";
		((Control)chkHorizontal).AutoSize = true;
		((Control)chkHorizontal).Location = new Point(331, 77);
		((Control)chkHorizontal).Name = "chkHorizontal";
		((Control)chkHorizontal).Size = new Size(73, 17);
		((Control)chkHorizontal).TabIndex = 9;
		((Control)chkHorizontal).Text = "Horizontal";
		((ButtonBase)chkHorizontal).UseVisualStyleBackColor = true;
		((Control)chkConsolidado).AutoSize = true;
		((Control)chkConsolidado).Location = new Point(209, 77);
		((Control)chkConsolidado).Name = "chkConsolidado";
		((Control)chkConsolidado).Size = new Size(84, 17);
		((Control)chkConsolidado).TabIndex = 8;
		((Control)chkConsolidado).Text = "Consolidado";
		((ButtonBase)chkConsolidado).UseVisualStyleBackColor = true;
		comboBox2.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)comboBox2).FormattingEnabled = true;
		comboBox2.Items.AddRange(new object[2] { "CORDOBAS", "DOLARES" });
		((Control)comboBox2).Location = new Point(319, 49);
		((Control)comboBox2).Name = "comboBox2";
		((Control)comboBox2).Size = new Size(102, 21);
		((Control)comboBox2).TabIndex = 7;
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(253, 51);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(46, 13);
		((Control)label4).TabIndex = 6;
		((Control)label4).Text = "Moneda";
		hasta.Format = (DateTimePickerFormat)2;
		((Control)hasta).Location = new Point(89, 73);
		((Control)hasta).Name = "hasta";
		((Control)hasta).Size = new Size(102, 20);
		((Control)hasta).TabIndex = 5;
		desde.Format = (DateTimePickerFormat)2;
		((Control)desde).Location = new Point(89, 48);
		((Control)desde).Name = "desde";
		((Control)desde).Size = new Size(102, 20);
		((Control)desde).TabIndex = 4;
		cmbReporte.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbReporte).FormattingEnabled = true;
		((Control)cmbReporte).Location = new Point(89, 23);
		((Control)cmbReporte).Name = "cmbReporte";
		((Control)cmbReporte).Size = new Size(332, 21);
		((Control)cmbReporte).TabIndex = 3;
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(23, 77);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(35, 13);
		((Control)label3).TabIndex = 2;
		((Control)label3).Text = "Hasta";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(23, 52);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(38, 13);
		((Control)label2).TabIndex = 1;
		((Control)label2).Text = "Desde";
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(23, 25);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(45, 13);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "Reporte";
		((Control)button1).Anchor = (AnchorStyles)9;
		((Control)button1).Location = new Point(656, 22);
		((Control)button1).Name = "button1";
		((Control)button1).Size = new Size(96, 23);
		((Control)button1).TabIndex = 5;
		((Control)button1).Text = "Guardar Formato";
		((ButtonBase)button1).UseVisualStyleBackColor = true;
		((Control)button1).Click += button1_Click;
		((Control)button2).Anchor = (AnchorStyles)9;
		((Control)button2).Location = new Point(656, 53);
		((Control)button2).Name = "button2";
		((Control)button2).Size = new Size(96, 23);
		((Control)button2).TabIndex = 6;
		((Control)button2).Text = "Cargar Formato";
		((ButtonBase)button2).UseVisualStyleBackColor = true;
		((Control)button2).Click += button2_Click;
		((Control)button3).Anchor = (AnchorStyles)9;
		((Control)button3).Location = new Point(656, 82);
		((Control)button3).Name = "button3";
		((Control)button3).Size = new Size(96, 23);
		((Control)button3).TabIndex = 7;
		((Control)button3).Text = "Exportar Archivo";
		((ButtonBase)button3).UseVisualStyleBackColor = true;
		((Control)button3).Click += button3_Click;
		((Control)button4).Anchor = (AnchorStyles)9;
		((Control)button4).Location = new Point(759, 82);
		((Control)button4).Name = "button4";
		((Control)button4).Size = new Size(96, 23);
		((Control)button4).TabIndex = 10;
		((Control)button4).Text = "Salir";
		((ButtonBase)button4).UseVisualStyleBackColor = true;
		((Control)button4).Click += button4_Click;
		((Control)button5).Anchor = (AnchorStyles)9;
		((Control)button5).Location = new Point(759, 53);
		((Control)button5).Name = "button5";
		((Control)button5).Size = new Size(96, 23);
		((Control)button5).TabIndex = 9;
		((Control)button5).Text = "Imprimir";
		((ButtonBase)button5).UseVisualStyleBackColor = true;
		((Control)button5).Click += button5_Click;
		((Control)button6).Anchor = (AnchorStyles)9;
		((Control)button6).Location = new Point(759, 22);
		((Control)button6).Name = "button6";
		((Control)button6).Size = new Size(96, 23);
		((Control)button6).TabIndex = 8;
		((Control)button6).Text = "Generar";
		((ButtonBase)button6).UseVisualStyleBackColor = true;
		((Control)button6).Click += button6_Click;
		((Control)label5).AutoSize = true;
		((Control)label5).Location = new Point(19, 149);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(91, 13);
		((Control)label5).TabIndex = 11;
		((Control)label5).Text = "Titulo del Reporte";
		((Control)txtTitulo).Location = new Point(116, 146);
		((Control)txtTitulo).Name = "txtTitulo";
		((Control)txtTitulo).Size = new Size(331, 20);
		((Control)txtTitulo).TabIndex = 12;
		((FileDialog)openFileDialog1).DefaultExt = "*.xml";
		((FileDialog)openFileDialog1).Filter = "(*.xml)|*.xml";
		((FileDialog)saveFileDialog1).DefaultExt = "*.xml";
		((FileDialog)saveFileDialog1).Filter = "(*.xml)|*.xml";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(868, 480);
		((Control)this).Controls.Add((Control)(object)txtTitulo);
		((Control)this).Controls.Add((Control)(object)label5);
		((Control)this).Controls.Add((Control)(object)button4);
		((Control)this).Controls.Add((Control)(object)button5);
		((Control)this).Controls.Add((Control)(object)button6);
		((Control)this).Controls.Add((Control)(object)button3);
		((Control)this).Controls.Add((Control)(object)button2);
		((Control)this).Controls.Add((Control)(object)button1);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Control)this).Controls.Add((Control)(object)gridControl1);
		((Control)this).Controls.Add((Control)(object)checkBox1);
		((Control)this).Name = "frmConsultaVentas";
		((Control)this).Text = "Reporte Dinamico";
		((Form)this).WindowState = (FormWindowState)2;
		((Form)this).Load += frmConsultaVentas_Load;
		((ISupportInitialize)gridControl1).EndInit();
		((ISupportInitialize)gridView1).EndInit();
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox1).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
