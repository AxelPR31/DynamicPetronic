using System;
using System.Windows.Forms;
using Exactus.Tools.Conexion;
using Exactus.Tools.Misc;

namespace DynamicReport;

internal static class Program
{
	private static Conexion cnx;

	private static Conexion cnxProxy;

	private static string proxyUser;

	private static string proxyPass;

	private static string servidor;

	[STAThread]
	private static void Main(string[] args)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		if (args.Length == 0)
		{
            //args = new string[5] { "erpadmin", "ne", "ine", "ine", "(local)" };
            args = new string[5] { "erpadmin", ".", "BCFOODS", "BCFOODS_2023", "(local)" };
        }
		string text = args[3];
		string text2 = args[2];
		string text3 = args[0];
		string text4 = args[1];
		cnx = new Conexion((TipoBDEnum)0, servidor, text, text2, text3, text4, "exerpadmin");
		SetConnectionProxy();
		if (string.IsNullOrEmpty(servidor) && args.Length == 5)
		{
			servidor = args[4];
			cnxProxy = new Conexion(cnx.TipoBaseDatos, servidor, cnx.BaseDatos, cnx.CompaniaActual, proxyUser, proxyPass);
		}
		Application.Run((Form)(object)new frmConsultaVentas(cnxProxy));
	}

	private static void ObtenerServidor()
	{
		string baseDatos = cnx.BaseDatos;
		string text = default(string);
		TipoBDEnum val = default(TipoBDEnum);
		string text2 = default(string);
		bool flag = Ini.ObtenerServidorBaseDatos(baseDatos, out servidor, out text, out val, out text2);
	}

	private static void SetConnectionProxy()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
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
}
