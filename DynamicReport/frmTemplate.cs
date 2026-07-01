using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Exactus.Tools.Conexion;
using Exactus.Tools.Misc;

namespace DynamicReport;

public class frmTemplate : Form
{
	private string servidor;

	private string proxyUser;

	private string proxyPass;

	protected Conexion cnx;

	protected Conexion cnxProxy;

	private IContainer components = null;

	public frmTemplate()
	{
		InitializeComponent();
	}

	public frmTemplate(Conexion conexion)
	{
		InitializeComponent();
		cnx = conexion;
		SetConnectionProxy();
	}

	private void ObtenerServidor()
	{
		string baseDatos = cnx.BaseDatos;
		string text = default(string);
		TipoBDEnum val = default(TipoBDEnum);
		string text2 = default(string);
		bool flag = Ini.ObtenerServidorBaseDatos(baseDatos, out servidor, out text, out val, out text2);
		servidor = Ini.GetExactusIniValue(baseDatos, "Servidor");
	}

	private void SetConnectionProxy()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		string text = cnx.UsuarioActual.ToUpper();
		if (cnx.DBAUser == text)
		{
			proxyUser = text;
			proxyPass = cnx.Clave;
		}
		else
		{
			proxyUser = "X" + text;
			proxyPass = string.Empty;
			Encoder.GetProxyPassword(text, proxyUser, out proxyPass);
		}
		ObtenerServidor();
		cnxProxy = new Conexion(cnx.TipoBaseDatos, servidor, cnx.BaseDatos, cnx.CompaniaActual, proxyUser, proxyPass);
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
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmTemplate));
		((Control)this).SuspendLayout();
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(242, 207);
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Control)this).Name = "frmTemplate";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "Titulo del Form";
		((Control)this).ResumeLayout(false);
	}
}
