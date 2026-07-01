using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace DynamicReport;

public class xrDinamico : XtraReport
{
	private bool Consolidado;

	private GridView Grid;

	private bool Temp;

	private int Anchor;

	private IContainer components = null;

	private DetailBand Detail;

	private PageHeaderBand PageHeader;

	private PageFooterBand PageFooter;

	private XRPageInfo xrPageInfo2;

	private XRPageInfo xrPageInfo1;

	public XRPictureBox logo;

	public XRLabel fecha;

	public XRLabel titulo;

	private TopMarginBand topMarginBand1;

	private BottomMarginBand bottomMarginBand1;

	private XRPageInfo xrPageInfo3;

	private XRLabel xrLabel3;

	private XRLabel xrLabel2;

	private XRPageInfo xrPageInfo4;

	private XRLabel xrLabel1;

	private XRPageInfo xrPageInfo6;

	private XRLabel xrLabel5;

	private XRLabel xrLabel4;

	private ReportHeaderBand ReportHeader;

	public xrDinamico()
	{
		InitializeComponent();
	}

	public xrDinamico(DataSet gridData, GridView gv, bool Consol, bool Horizontal)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		components = null;
		Grid = new GridView();
		Consolidado = false;
		Temp = false;
		Anchor = 300;
		InitializeComponent();
		Grid = gv;
		Consolidado = Consol;
		((XtraReport)this).Landscape = Horizontal;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		((XtraReportBase)this).DataSource = gridData;
		((XtraReportBase)this).DataMember = gridData.Tables[0].TableName;
		for (int i = ((ColumnView)gv).GroupCount - 1; i >= 0; i += -1)
		{
			InsertGroupBand(((ColumnView)gv).GroupedColumns[i], i);
			Temp = true;
		}
		ReportFooterBand val = new ReportFooterBand();
		((XRControl)val).Height = 25;
		((XtraReportBase)this).Bands.Add((Band)(object)val);
		int num = 0;
		while (num < ((ReadOnlyCollectionBase)(object)((ColumnView)gv).VisibleColumns).Count)
		{
			int num2 = ((CollectionBase)(object)((ColumnView)gv).Columns).Count - 1;
			for (int j = 0; j <= num2; j++)
			{
				if (((ColumnView)gv).Columns[j].Visible && ((ColumnView)gv).Columns[j].GroupIndex < 0 && ((ColumnView)gv).Columns[j].VisibleIndex == num)
				{
					arrayList.Add(((ColumnView)gv).Columns[j].FieldName);
					arrayList2.Add(((ColumnView)gv).Columns[j].FieldName);
					arrayList3.Add(((ColumnView)gv).Columns[j].ColumnType.Name);
					num++;
				}
			}
		}
		InitTables(arrayList, arrayList2, arrayList3);
		int num3 = ((XtraReport)this).PageWidth - (((XtraReport)this).Margins.Left + ((XtraReport)this).Margins.Right);
		Point point = new Point(num3, 0);
		((XRControl)titulo).WidthF = num3;
		((XRControl)fecha).WidthF = num3;
		((XRControl)xrLabel1).WidthF = num3 - 67;
		((XRControl)xrLabel2).WidthF = num3 - 67;
		((XRControl)xrLabel3).WidthF = num3 - 67;
		((XRControl)xrPageInfo6).WidthF = num3;
		((XRControl)xrPageInfo4).WidthF = num3;
		((XRControl)xrPageInfo3).WidthF = num3;
		((XRControl)xrPageInfo1).WidthF = num3;
	}

	public void InitTables(ArrayList columns, ArrayList columnsFL, ArrayList columnsDT)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Expected O, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Expected O, but got Unknown
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Expected O, but got Unknown
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Expected O, but got Unknown
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Expected O, but got Unknown
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Expected O, but got Unknown
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Expected O, but got Unknown
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Expected O, but got Unknown
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Expected O, but got Unknown
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b2: Expected O, but got Unknown
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Expected O, but got Unknown
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Expected O, but got Unknown
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Expected O, but got Unknown
		int count = columns.Count;
		int num = ((XtraReport)this).PageWidth - (((XtraReport)this).Margins.Left + ((XtraReport)this).Margins.Right);
		int num2 = (int)Math.Round((double)num / (double)count);
		XRTable val = new XRTable();
		XRTableRow val2 = new XRTableRow();
		XRTable val3 = new XRTable();
		XRTableRow val4 = new XRTableRow();
		XRTable val5 = new XRTable();
		XRTableRow val6 = new XRTableRow();
		int i = 0;
		int width = ((ColumnView)Grid).Columns[columnsFL[i].ToString()].Width;
		for (; i < count; i++)
		{
			width = ((ColumnView)Grid).Columns[columnsFL[i].ToString()].Width;
			XRTableCell val7 = new XRTableCell();
			((XRControl)val7).Font = new Font("Times New Roman", 8f, (FontStyle)1);
			((XRControl)val7).TextAlignment = (TextAlignment)16;
			switch (columnsDT[i].ToString())
			{
			case "Decimal":
				((XRControl)val7).Width = width;
				((XRControl)val7).TextAlignment = (TextAlignment)64;
				break;
			case "Int32":
				((XRControl)val7).Width = width;
				((XRControl)val7).TextAlignment = (TextAlignment)64;
				break;
			case "DateTime":
				((XRControl)val7).Width = ((!Consolidado) ? 40 : 0);
				((XRControl)val7).TextAlignment = (TextAlignment)32;
				((XRControl)val7).Visible = !Consolidado;
				break;
			default:
				if (((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length < 20)
				{
					((XRControl)val7).Width = ((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length * 5;
				}
				break;
			}
			((XRControl)val7).Text = columns[i].ToString();
			val2.Cells.Add(val7);
			XRTableCell val8 = new XRTableCell();
			((XRControl)val8).TextAlignment = (TextAlignment)16;
			((XRControl)val8).Font = new Font("Times New Roman", 8f, (FontStyle)0);
			switch (columnsDT[i].ToString())
			{
			case "Decimal":
				((XRControl)val8).Width = width;
				((XRControl)val8).DataBindings.Add("Text", (object)null, columnsFL[i].ToString(), "{0:n2}");
				((XRControl)val8).TextAlignment = (TextAlignment)64;
				break;
			case "DateTime":
				((XRControl)val8).DataBindings.Add("Text", (object)null, columnsFL[i].ToString(), "{0:dd/MM/yyyy}");
				((XRControl)val8).TextAlignment = (TextAlignment)32;
				((XRControl)val8).Width = ((!Consolidado) ? 40 : 0);
				break;
			case "Int32":
				((XRControl)val8).DataBindings.Add("Text", (object)null, columnsFL[i].ToString(), "{0:n0}");
				((XRControl)val8).TextAlignment = (TextAlignment)64;
				((XRControl)val8).Width = ((!Consolidado) ? 40 : 0);
				break;
			default:
				((XRControl)val8).DataBindings.Add("Text", (object)null, columnsFL[i].ToString());
				((XRControl)val8).TextAlignment = (TextAlignment)16;
				if (((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length < 20)
				{
					((XRControl)val8).Width = ((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length * 5;
				}
				break;
			}
			val4.Cells.Add(val8);
			XRTableCell val9 = new XRTableCell();
			((XRControl)val9).DataBindings.Add("Text", (object)null, columnsFL[i].ToString());
			((XRControl)val9).TextAlignment = (TextAlignment)16;
			switch (columnsDT[i].ToString())
			{
			case "Decimal":
			{
				XRSummary val10 = new XRSummary();
				val10.FormatString = "{0:n2}";
				val10.Running = (SummaryRunning)2;
				((XRLabel)val9).Summary = val10;
				((XRControl)val9).Width = width;
				((XRControl)val9).TextAlignment = (TextAlignment)64;
				break;
			}
			case "Int32":
			{
				XRSummary val11 = new XRSummary();
				val11.FormatString = "{0:n0}";
				val11.Running = (SummaryRunning)2;
				((XRLabel)val9).Summary = val11;
				((XRControl)val9).Width = width;
				((XRControl)val9).TextAlignment = (TextAlignment)64;
				break;
			}
			case "DateTime":
				((XRControl)val9).Width = ((!Consolidado) ? 40 : 0);
				((XRControl)val9).Visible = false;
				break;
			default:
				if (((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length < 20)
				{
					((XRControl)val9).Width = ((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length * 5;
				}
				((XRControl)val9).Visible = false;
				break;
			}
			val6.Cells.Add(val9);
		}
		Point location;
		if (Consolidado)
		{
			XRLabel val12 = new XRLabel();
			((XRControl)val12).Text = ((((ColumnView)Grid).GroupCount > 0) ? ((ColumnView)Grid).GroupedColumns[0].FieldName : "Nombre");
			Size size = new Size(Anchor, 18);
			((XRControl)val12).Size = size;
			location = new Point(0, 120);
			((XRControl)val12).Location = location;
			((XRControl)val12).Borders = (BorderSide)8;
			((XRControl)((XtraReportBase)this).Bands[(BandKind)2]).Controls.Add((XRControl)(object)val12);
		}
		val.Rows.Add(val2);
		((XRControl)val).Width = num - ((Temp & Consolidado) ? Anchor : 0);
		((XRControl)val).Borders = (BorderSide)8;
		location = (((XRControl)val).Location = new Point((Temp & Consolidado) ? Anchor : 0, 120));
		((XRControl)val).Height = 19;
		val3.Rows.Add(val4);
		((XRControl)val3).Width = num - ((Temp & Consolidado) ? Anchor : 0);
		location = (((XRControl)val3).Location = new Point((Temp & Consolidado) ? Anchor : 0, 0));
		((XRControl)val3).Height = 19;
		val5.Rows.Add(val6);
		((XRControl)val5).Width = num - ((Temp & Consolidado) ? Anchor : 0);
		location = (((XRControl)val5).Location = new Point((Temp & Consolidado) ? Anchor : 0, 0));
		((XRControl)val5).Font = new Font("Arial", 8f, (FontStyle)1);
		((XRControl)val5).Borders = (BorderSide)2;
		((XRControl)val5).Height = 19;
		((XRControl)((XtraReportBase)this).Bands[(BandKind)2]).Controls.Add((XRControl)(object)val);
		((XRControl)((XtraReportBase)this).Bands[(BandKind)16]).Controls.Add((XRControl)(object)val3);
		try
		{
			int num3 = ((CollectionBase)(object)((XtraReportBase)this).Bands).Count - 1;
			for (int j = 0; j <= num3; j++)
			{
				if (!(((((object)((XtraReportBase)this).Bands[j]).GetType().FullName == "DevExpress.XtraReports.UI.GroupHeaderBand") & Consolidado) | ((((object)((XtraReportBase)this).Bands[j]).GetType().FullName == "DevExpress.XtraReports.UI.GroupFooterBand") & !Consolidado)))
				{
					continue;
				}
				i = 0;
				XRTableRow val13 = new XRTableRow();
				XRTable val14 = new XRTable();
				for (; i < count; i++)
				{
					XRTableCell val15 = new XRTableCell();
					width = ((ColumnView)Grid).Columns[columnsFL[i].ToString()].Width;
					((XRControl)val15).DataBindings.Add("Text", (object)null, columnsFL[i].ToString());
					((XRControl)val15).TextAlignment = (TextAlignment)16;
					switch (columnsDT[i].ToString())
					{
					case "Decimal":
					{
						XRSummary val17 = new XRSummary();
						val17.FormatString = "{0:n2}";
						val17.Running = (SummaryRunning)1;
						((XRLabel)val15).Summary = val17;
						((XRControl)val15).Width = width;
						((XRControl)val15).TextAlignment = (TextAlignment)64;
						break;
					}
					case "Int32":
					{
						XRSummary val18 = new XRSummary();
						val18.FormatString = "{0:n0}";
						val18.Running = (SummaryRunning)1;
						((XRLabel)val15).Summary = val18;
						((XRControl)val15).Width = width;
						((XRControl)val15).TextAlignment = (TextAlignment)64;
						break;
					}
					case "DateTime":
						((XRControl)val15).Width = 40;
						((XRControl)val15).Visible = false;
						break;
					default:
					{
						XRSummary val16 = new XRSummary();
						val16.Func = (SummaryFunc)5;
						val16.FormatString = "{0}";
						val16.Running = (SummaryRunning)1;
						if (((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length < 40)
						{
							((XRControl)val15).Width = ((ColumnView)Grid).GetRowCellValue(0, columns[i].ToString()).ToString().Length * 5;
						}
						((XRControl)val15).Visible = Consolidado;
						break;
					}
					}
					val13.Cells.Add(val15);
				}
				val14.Rows.Add(val13);
				((XRControl)val14).Width = num - ((Temp & Consolidado) ? Anchor : 0);
				location = new Point((Temp & Consolidado) ? Anchor : 0);
				((XRControl)val14).Location = location;
				((XRControl)val14).Height = 25;
				if (Consolidado)
				{
					((XRControl)val14).Font = new Font("Arial", 8f, (FontStyle)0);
				}
				else
				{
					((XRControl)val14).Font = new Font("Arial", 8f, (FontStyle)1);
				}
				((XRControl)((XtraReportBase)this).Bands[j]).Controls.Add((XRControl)(object)val14);
				if (((object)((XtraReportBase)this).Bands[j]).GetType().FullName == "DevExpress.XtraReports.UI.GroupHeaderBand" && ((GroupBand)((XtraReportBase)this).Bands[j]).Level > 0)
				{
					((XRControl)val14).Font = new Font("Arial", 8f, (FontStyle)1);
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			((XRControl)((XtraReportBase)this).Bands[(BandKind)128]).Controls.Add((XRControl)(object)val5);
		}
		catch (Exception)
		{
		}
		((XRControl)Detail).Visible = !Consolidado;
	}

	private void InsertGroupBand(GridColumn gridColumn, int i)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		GroupHeaderBand val = new GroupHeaderBand();
		((XRControl)val).Height = 25;
		XRLabel val2 = new XRLabel();
		((XRControl)val2).DataBindings.Add("Text", ((XtraReportBase)this).DataSource, gridColumn.FieldName);
		Size size = new Size(Anchor, 25);
		((XRControl)val2).Size = size;
		Point location = new Point(i * 20, 0);
		((XRControl)val2).Location = location;
		if (Consolidado)
		{
			((XRControl)val2).Font = new Font("Arial", 8f, (FontStyle)0);
		}
		else
		{
			((XRControl)val2).Font = new Font("Arial", 8f, (FontStyle)1);
		}
		((XRControl)val2).TextAlignment = (TextAlignment)16;
		((XRControl)val).Controls.Add((XRControl)(object)val2);
		GroupField val3 = (((int)gridColumn.SortOrder != 1) ? new GroupField(gridColumn.FieldName, (XRColumnSortOrder)2) : new GroupField(gridColumn.FieldName, (XRColumnSortOrder)1));
		val.GroupFields.Add(val3);
		((XtraReportBase)this).Bands.Add((Band)(object)val);
		GroupFooterBand val4 = new GroupFooterBand();
		((XRControl)val4).Height = 25;
		((XtraReportBase)this).Bands.Add((Band)(object)val4);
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
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Expected O, but got Unknown
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected O, but got Unknown
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Expected O, but got Unknown
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Expected O, but got Unknown
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Expected O, but got Unknown
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Expected O, but got Unknown
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Expected O, but got Unknown
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Expected O, but got Unknown
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Expected O, but got Unknown
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Expected O, but got Unknown
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccf: Expected O, but got Unknown
		Detail = new DetailBand();
		PageHeader = new PageHeaderBand();
		xrLabel5 = new XRLabel();
		xrLabel4 = new XRLabel();
		xrPageInfo6 = new XRPageInfo();
		xrLabel3 = new XRLabel();
		xrLabel2 = new XRLabel();
		xrPageInfo4 = new XRPageInfo();
		xrLabel1 = new XRLabel();
		xrPageInfo3 = new XRPageInfo();
		fecha = new XRLabel();
		logo = new XRPictureBox();
		titulo = new XRLabel();
		PageFooter = new PageFooterBand();
		xrPageInfo2 = new XRPageInfo();
		xrPageInfo1 = new XRPageInfo();
		topMarginBand1 = new TopMarginBand();
		bottomMarginBand1 = new BottomMarginBand();
		ReportHeader = new ReportHeaderBand();
		((ISupportInitialize)this).BeginInit();
		((XRControl)Detail).HeightF = 0f;
		((XRControl)Detail).Name = "Detail";
		((XRControl)Detail).Padding = new PaddingInfo(0, 0, 0, 0, 100f);
		((XRControl)Detail).TextAlignment = (TextAlignment)1;
		((XRControl)PageHeader).Controls.AddRange((XRControl[])(object)new XRControl[2]
		{
			(XRControl)fecha,
			(XRControl)titulo
		});
		((XRControl)PageHeader).Font = new Font("Times New Roman", 9.75f);
		((XRControl)PageHeader).HeightF = 75.20834f;
		((XRControl)PageHeader).Name = "PageHeader";
		((XRControl)PageHeader).Padding = new PaddingInfo(0, 0, 0, 0, 100f);
		((XRControl)PageHeader).StylePriority.UseFont = false;
		((XRControl)PageHeader).TextAlignment = (TextAlignment)1;
		((XRControl)xrLabel5).Font = new Font("Times New Roman", 8f, (FontStyle)1);
		((XRControl)xrLabel5).LocationFloat = new PointFloat(3.178914E-05f, 72.20834f);
		((XRControl)xrLabel5).Name = "xrLabel5";
		((XRControl)xrLabel5).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)xrLabel5).SizeF = new SizeF(249.2916f, 17.79167f);
		((XRControl)xrLabel5).StylePriority.UseFont = false;
		((XRControl)xrLabel5).StylePriority.UseTextAlignment = false;
		((XRControl)xrLabel5).Text = "";
		((XRControl)xrLabel5).TextAlignment = (TextAlignment)2;
		((XRControl)xrLabel4).Font = new Font("Times New Roman", 8f, (FontStyle)1);
		((XRControl)xrLabel4).LocationFloat = new PointFloat(3.178914E-05f, 59.62499f);
		((XRControl)xrLabel4).Name = "xrLabel4";
		((XRControl)xrLabel4).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)xrLabel4).SizeF = new SizeF(249.2916f, 12.58334f);
		((XRControl)xrLabel4).StylePriority.UseFont = false;
		((XRControl)xrLabel4).StylePriority.UseTextAlignment = false;
		((XRControl)xrLabel4).Text = "Empresa Nicaragüense del Petroleo";
		((XRControl)xrLabel4).TextAlignment = (TextAlignment)2;
		((XRControl)xrPageInfo6).Font = new Font("Arial", 8f);
		xrPageInfo6.Format = "{0}";
		((XRControl)xrPageInfo6).LocationFloat = new PointFloat(0f, 41.62499f);
		((XRControl)xrPageInfo6).Name = "xrPageInfo6";
		((XRControl)xrPageInfo6).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)xrPageInfo6).SizeF = new SizeF(749.9999f, 18f);
		((XRControl)xrPageInfo6).StylePriority.UseFont = false;
		((XRControl)xrPageInfo6).StylePriority.UseTextAlignment = false;
		((XRControl)xrPageInfo6).TextAlignment = (TextAlignment)64;
		((XRControl)xrLabel3).Font = new Font("Arial", 8f);
		((XRControl)xrLabel3).LocationFloat = new PointFloat(0f, 42.00001f);
		((XRControl)xrLabel3).Name = "xrLabel3";
		((XRControl)xrLabel3).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)xrLabel3).SizeF = new SizeF(682.0001f, 21.00001f);
		((XRControl)xrLabel3).StylePriority.UseFont = false;
		((XRControl)xrLabel3).StylePriority.UseTextAlignment = false;
		((XRControl)xrLabel3).Text = "Página:";
		((XRControl)xrLabel3).TextAlignment = (TextAlignment)64;
		((XRControl)xrLabel2).Font = new Font("Arial", 8f);
		((XRControl)xrLabel2).LocationFloat = new PointFloat(0f, 21f);
		((XRControl)xrLabel2).Name = "xrLabel2";
		((XRControl)xrLabel2).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)xrLabel2).SizeF = new SizeF(682.0001f, 21.00001f);
		((XRControl)xrLabel2).StylePriority.UseFont = false;
		((XRControl)xrLabel2).StylePriority.UseTextAlignment = false;
		((XRControl)xrLabel2).Text = "Hora:";
		((XRControl)xrLabel2).TextAlignment = (TextAlignment)64;
		((XRControl)xrPageInfo4).Font = new Font("Arial", 8f);
		xrPageInfo4.Format = "{0:hh:mm tt}";
		((XRControl)xrPageInfo4).LocationFloat = new PointFloat(0f, 21f);
		((XRControl)xrPageInfo4).Name = "xrPageInfo4";
		((XRControl)xrPageInfo4).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		xrPageInfo4.PageInfo = (PageInfo)16;
		((XRControl)xrPageInfo4).SizeF = new SizeF(750f, 21f);
		((XRControl)xrPageInfo4).StylePriority.UseFont = false;
		((XRControl)xrPageInfo4).StylePriority.UseTextAlignment = false;
		((XRControl)xrPageInfo4).TextAlignment = (TextAlignment)64;
		((XRControl)xrLabel1).Font = new Font("Arial", 8f);
		((XRControl)xrLabel1).LocationFloat = new PointFloat(0f, 0f);
		((XRControl)xrLabel1).Name = "xrLabel1";
		((XRControl)xrLabel1).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)xrLabel1).SizeF = new SizeF(682.0001f, 21.00001f);
		((XRControl)xrLabel1).StylePriority.UseFont = false;
		((XRControl)xrLabel1).StylePriority.UseTextAlignment = false;
		((XRControl)xrLabel1).Text = "Fecha:";
		((XRControl)xrLabel1).TextAlignment = (TextAlignment)64;
		((XRControl)xrPageInfo3).Font = new Font("Arial", 8f);
		xrPageInfo3.Format = "{0:dd/MM/yyyy}";
		((XRControl)xrPageInfo3).LocationFloat = new PointFloat(3.178914E-05f, 0f);
		((XRControl)xrPageInfo3).Name = "xrPageInfo3";
		((XRControl)xrPageInfo3).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		xrPageInfo3.PageInfo = (PageInfo)16;
		((XRControl)xrPageInfo3).SizeF = new SizeF(750f, 21f);
		((XRControl)xrPageInfo3).StylePriority.UseFont = false;
		((XRControl)xrPageInfo3).StylePriority.UseTextAlignment = false;
		((XRControl)xrPageInfo3).TextAlignment = (TextAlignment)64;
		((XRControl)fecha).Font = new Font("Times New Roman", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((XRControl)fecha).LocationFloat = new PointFloat(0f, 21.00001f);
		((XRControl)fecha).Name = "fecha";
		((XRControl)fecha).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)fecha).SizeF = new SizeF(750f, 25f);
		((XRControl)fecha).StylePriority.UseFont = false;
		((XRControl)fecha).StylePriority.UseTextAlignment = false;
		((XRControl)fecha).Text = "fecha";
		((XRControl)fecha).TextAlignment = (TextAlignment)32;
		((XRControl)logo).AnchorVertical = (VerticalAnchorStyles)1;
		((XRControl)logo).LocationFloat = new PointFloat(72.9167f, 0f);
		((XRControl)logo).Name = "logo";
		((XRControl)logo).SizeF = new SizeF(89.91659f, 57.99999f);
		logo.Sizing = (ImageSizeMode)1;
		((XRControl)titulo).Font = new Font("Times New Roman", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((XRControl)titulo).LocationFloat = new PointFloat(0f, 0f);
		((XRControl)titulo).Name = "titulo";
		((XRControl)titulo).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)titulo).SizeF = new SizeF(750f, 25.00001f);
		((XRControl)titulo).StylePriority.UseFont = false;
		((XRControl)titulo).StylePriority.UseTextAlignment = false;
		((XRControl)titulo).Text = "titulo";
		((XRControl)titulo).TextAlignment = (TextAlignment)32;
		((XRControl)PageFooter).Controls.AddRange((XRControl[])(object)new XRControl[2]
		{
			(XRControl)xrPageInfo2,
			(XRControl)xrPageInfo1
		});
		((XRControl)PageFooter).HeightF = 84.00001f;
		((XRControl)PageFooter).Name = "PageFooter";
		((XRControl)PageFooter).Padding = new PaddingInfo(0, 0, 0, 0, 100f);
		((XRControl)PageFooter).TextAlignment = (TextAlignment)1;
		((XRControl)xrPageInfo2).Font = new Font("Times New Roman", 6.75f, (FontStyle)2, (GraphicsUnit)3, (byte)0);
		xrPageInfo2.Format = "{0:dd/MM/yyyy}";
		((XRControl)xrPageInfo2).LocationFloat = new PointFloat(0f, 0f);
		((XRControl)xrPageInfo2).Name = "xrPageInfo2";
		((XRControl)xrPageInfo2).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		xrPageInfo2.PageInfo = (PageInfo)16;
		((XRControl)xrPageInfo2).SizeF = new SizeF(67f, 17f);
		((XRControl)xrPageInfo2).StylePriority.UseFont = false;
		((XRControl)xrPageInfo1).Font = new Font("Times New Roman", 6.75f, (FontStyle)2, (GraphicsUnit)3, (byte)0);
		xrPageInfo1.Format = "Pagina {0} de {1}";
		((XRControl)xrPageInfo1).LocationFloat = new PointFloat(0f, 0f);
		((XRControl)xrPageInfo1).Name = "xrPageInfo1";
		((XRControl)xrPageInfo1).Padding = new PaddingInfo(2, 2, 0, 0, 100f);
		((XRControl)xrPageInfo1).SizeF = new SizeF(750.3333f, 17f);
		((XRControl)xrPageInfo1).StylePriority.UseFont = false;
		((XRControl)xrPageInfo1).StylePriority.UseTextAlignment = false;
		((XRControl)xrPageInfo1).TextAlignment = (TextAlignment)4;
		((XRControl)topMarginBand1).HeightF = 33.33333f;
		((XRControl)topMarginBand1).Name = "topMarginBand1";
		((XRControl)bottomMarginBand1).HeightF = 50f;
		((XRControl)bottomMarginBand1).Name = "bottomMarginBand1";
		((XRControl)ReportHeader).Controls.AddRange((XRControl[])(object)new XRControl[9]
		{
			(XRControl)logo,
			(XRControl)xrLabel5,
			(XRControl)xrLabel4,
			(XRControl)xrPageInfo6,
			(XRControl)xrPageInfo3,
			(XRControl)xrLabel1,
			(XRControl)xrPageInfo4,
			(XRControl)xrLabel2,
			(XRControl)xrLabel3
		});
		((XRControl)ReportHeader).HeightF = 90.00002f;
		((XRControl)ReportHeader).Name = "ReportHeader";
		((XtraReportBase)this).Bands.AddRange((Band[])(object)new Band[6]
		{
			(Band)Detail,
			(Band)PageHeader,
			(Band)PageFooter,
			(Band)topMarginBand1,
			(Band)bottomMarginBand1,
			(Band)ReportHeader
		});
		((XtraReport)this).Margins = new Margins(50, 50, 33, 50);
		((XtraReport)this).ShowPreviewMarginLines = false;
		((XtraReport)this).Version = "12.1";
		((ISupportInitialize)this).EndInit();
	}
}
