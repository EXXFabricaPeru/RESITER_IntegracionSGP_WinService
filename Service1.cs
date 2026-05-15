using System;
using System.Data;
using System.ServiceProcess;
using FEX.Library.Utils;
using FEX.Core.Component;
using System.Windows.Forms;
using System.Timers;

namespace FEX.CL.ServicioIntegracionSAP_SGP_v2
{
    public partial class Service1 : ServiceBase
    {
        public Service1()
        {
            InitializeComponent();
        }

        private System.Timers.Timer oTimer = null;
        bool blnInicio;
        Library.Licencia.LICENCIAS ClsLicencias = new Library.Licencia.LICENCIAS();
        Library.Dominio.LICENCIA ObjLicencia;
        FEX.Core.Dominio.FEXCONFG ConfgFex;
        FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCore;
        FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConex;
        Library.Utils.Utilidades Utils = new Library.Utils.Utilidades();
        DataTable lstCompany;

        string RutaLogServ = Application.StartupPath + "\\LOG\\SERV-INT-SAP_SGP\\" + DateTime.Now.Year.ToString() + "\\" + DateTime.Now.Month.ToString();
        string NombreLogServ = "\\LOG-SERV-INT-SAP_SGP-" + DateTime.Now.Day.ToString();
        string processname = System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetExecutingAssembly().ManifestModule.Name);

       
        string RutaLogFex = string.Empty;
        string NombreLogFex = string.Empty;

        private bool LeerLicencia(bool escriblog)
        {
            try
            {
              
                ExxisCore = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                ExxisConex = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCore.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();

                Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Cargando Licencia ", NombreLogServ, RutaLogServ, escriblog);

                string directoryLicen = "";
                directoryLicen = Application.StartupPath + "\\Licencia.ini";
                ObjLicencia = ClsLicencias.ObtenerLicencia(directoryLicen);

                if (ObjLicencia.LicVigente == false)
                {

                    Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " La Licencia esta caducada o no es Valida, Favor verifique.", NombreLogServ, RutaLogServ, true);
                    Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Licencia " + ObjLicencia.DbServerType, NombreLogServ, RutaLogServ, true);
                    Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Licencia " + ObjLicencia.DbConnectType, NombreLogServ, RutaLogServ, true);
                    Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Licencia " + ObjLicencia.CompanyDB, NombreLogServ, RutaLogServ, true);
                    Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Licencia " + ObjLicencia.FecIni, NombreLogServ, RutaLogServ, true);
                    Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Licencia " + ObjLicencia.FecFin, NombreLogServ, RutaLogServ, true);
                }
                else
                {
                    Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Licencia Valida hasta " + ObjLicencia.FecFin, NombreLogServ, RutaLogServ, escriblog);
                }

                //'Parametros de conexion
                ExxisCore.DBServer.BaseDatos = ObjLicencia.CompanyDB;
                ExxisCore.DBServer.BaseDatosFex = ObjLicencia.CompanyDB;
                ExxisCore.DBServer.Servidor = ObjLicencia.Server;
                ExxisCore.DBServer.Usuario = ObjLicencia.UsuarioBasedatos;
                ExxisCore.DBServer.Pass = ObjLicencia.PassUsuarioBasedatos;
                ExxisCore.DBServer.DriverConex = ObjLicencia.DriverConex;
                ExxisCore.DBServer.sDbServerType = ObjLicencia.DbServerType;
                ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                Utilidades.Log(DateTime.Now.ToString() + " Componente : " + processname + " Cargando datos FEX ", NombreLogServ, RutaLogServ, escriblog);

                //'COMO LA CONFIGURACION DE FEX ES UNICA BUSCAMOS EL PRIMER REGISTRO ID 1
                ConfgFex = FEXCONFGComponent.ObtenerPorID(ExxisCore.DBServer, 1);

            }
            catch (Exception exl)
            {
                return false;
            }

            return true;
        }

        protected override void OnStart(string[] args)
        {
            try
            {

                if (!LeerLicencia(false))
                {
                    return;
                }

                bool creaLog = (ConfgFex.RegistraLOG == "Y") ? true : false;
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Seteando Intervalo a oTimer", NombreLogServ, RutaLogServ, creaLog);
                try
                {
                    Utilidades.Log(DateTime.Now + " Componente : " + processname + " Timer " + ConfgFex.IntervaloServMonitor.ToString(), NombreLogServ, RutaLogServ, creaLog);
                     oTimer = new System.Timers.Timer(ConfgFex.IntervaloServMonitor);                
                }
                catch (Exception ex)
                {
                    Utilidades.Log(DateTime.Now + " Componente : " + processname + " Intervalo con problemas, Set default 1200000 Set the Interval to 1 seconds (1000 milliseconds). oTimer", NombreLogServ, RutaLogServ, creaLog);
                    oTimer = new System.Timers.Timer(600000);
                }

                try
                {
                    oTimer.Interval = ConfgFex.IntervaloServMonitor;                 
                }
                catch (Exception _ex)
                {
                    Utilidades.Log(DateTime.Now + " Componente : " + processname + " Intervalo con problemas, Seteo default 1200000 Set the Interval to 1 seconds (1000 milliseconds). oTimer.Interval ", NombreLogServ, RutaLogServ, creaLog);
                    oTimer.Interval = 600000;
                }
                oTimer.AutoReset = true;
                oTimer.Enabled = true;
                oTimer.Elapsed += oTimer_Elapsed;
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Timer Start() ", NombreLogServ, RutaLogServ, creaLog);
                oTimer.Start();
            }
            catch (Exception _ex)
            {
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Mensaje " + _ex.Message, NombreLogServ, RutaLogServ, true);
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Catch " + _ex.ToString(), NombreLogServ, RutaLogServ, true);
            }

        }


        private void oTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                if (blnInicio == false)
                {
                    blnInicio = true;
                    System.Threading.Thread tarea;                    
                    tarea = new System.Threading.Thread(new System.Threading.ThreadStart(this.proceso));
                    tarea.Start();                  
                    while (!tarea.IsAlive) ;
                    blnInicio = false;
                }
            }
            catch (Exception _ex)
            {
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Mensaje : " + _ex.Message, NombreLogServ, RutaLogServ, true);
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Detalle : " + _ex.ToString(), NombreLogServ, RutaLogServ, true);
            }

        }

        // Inicio del Proceso integración
        private void proceso()
        {
            RutaLogServ = Application.StartupPath + "\\LOG\\SERV-INT-SAP_SGP\\" + DateTime.Now.Year.ToString() + "\\" + DateTime.Now.Month.ToString();
            NombreLogServ = "\\LOG-SERV-INT-SAP_SGP-" + DateTime.Now.Day.ToString();
            bool creaLog = (ConfgFex.RegistraLOG == "Y") ? true : false;
            LeerLicencia(true);
            if (!LeerLicencia(false))
            {
                return;
            }        
            Utilidades.Log(DateTime.Now + " Componente : " + processname + " Iniciando Proceso de Integracion de Documentos Recibidos a SGP ", NombreLogServ, RutaLogServ, creaLog);
            InicioBug.Run(creaLog);
            Utilidades.Log(DateTime.Now + " Componente : " + processname + " Finalizando Proceso de Integracion de Documentos Recibidos a SGP ", NombreLogServ, RutaLogServ, creaLog);
        }


        protected override void OnStop()
        {

        }



    }
}
