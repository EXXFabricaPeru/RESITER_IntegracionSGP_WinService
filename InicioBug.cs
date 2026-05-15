using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Configuration;
using FEX.Library.Utils;
using FEX.Core.Component;
using FEX.Core.Dominio;
using FEX.Core.Dominio.Enumeracion;
using FEX.CL.Core.Entidad;
using System.Windows.Forms;
using System.Timers;
using System.IO;
using FEX.CL.SEND.Entidad.Mensajeria;
using FEX.NOTIFICACIONES.Entidad;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;


namespace FEX.CL.ServicioIntegracionSAP_SGP_v2
{
    class InicioBug
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            //LeerLicencia(true);
            //  proceso();
            InicioBug obg = new InicioBug();
            obg.LeerLicencia(true);
            obg.proceso();

        }



        static private int errors = 0;
        static private string _strLog = string.Empty;


        static Library.Licencia.LICENCIAS ClsLicencias = new Library.Licencia.LICENCIAS();
        static Library.Dominio.LICENCIA ObjLicencia;


        static public FEX.Core.Dominio.FEXLOG oFexLog = new FEX.Core.Dominio.FEXLOG();


        static FEX.Core.Dominio.FEXCONFG ConfgFex;

        static FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCore;
        static FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConex;
        Library.Utils.Utilidades Utils = new Library.Utils.Utilidades();
        static DataTable lstCompany;

        static string RutaLogServ = Application.StartupPath + "\\LOG\\SERV-INT-SAP_SGP\\" + DateTime.Now.Year.ToString() + "\\" + DateTime.Now.Month.ToString();
        static string NombreLogServ = "\\LOG-SERV-INT-SAP_SGP-" + DateTime.Now.Day.ToString();
        static string processname = System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetExecutingAssembly().ManifestModule.Name);

        //Publicas correspondientes a Class Auto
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

        //Proceso Deserialización XML
        public static void deserializarXML(FEX.Core.Dominio.FEXCOMPANY ObjCompany, FEX.CL.Core.Entidad.DTERecepcion ObjRecepcion, string RutaWS, bool creaLog, int Contador)
        {
            try
            {
                bool aplicaRefOC = false;
                FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " Iniciando proceso deserializarXML() ", creaLog, processname);
                ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                string directoryXML = ObjRecepcion.PathXML; // ConfgFex.RutaFex + ObjCompany.RutaRec + ObjRecepcion.PathXML;
                if (ObjRecepcion.PathPDF == null)
                {
                    ObjRecepcion.PathPDF = "PLANTILLA.PDF";
                }
                string directoryPDF = ObjRecepcion.PathPDF; // ConfgFex.RutaFex + ObjCompany.RutaRec + ObjRecepcion.PathPDF;
                XmlDocument objXML = new XmlDocument();
                objXML.PreserveWhitespace = false;
                objXML.Load(@directoryXML);
                string strLocal = objXML.DocumentElement.LocalName;
                string tipdte = null, folio = null, fechemis = null, rutemis = null, razonsoc = null, acteco = null, rutrecep = null, razonsocrecep = null, mntneto = null, mnttotal = null, mntiva = null, fechvenc = null, dvrtrcp = null, rtrcpdv = null, dvrtmsr = null, rtmsrdv = null;
                if (strLocal == "DTE")
                {
                    FEX.CL.Esquema.DTE _objDTE = new FEX.CL.Esquema.DTE();
                    string xml = objXML.InnerXml;
                    if (!xml.Contains("xmlns=\"http://www.sii.cl/SiiDte"))
                    {
                        xml = xml.Replace("<DTE version=\"1.0\">", "<DTE xmlns=\"http://www.sii.cl/SiiDte\" version =\"1.0\">");
                    }
                    try
                    {
                        _objDTE = (FEX.CL.Esquema.DTE)Deserialize(xml, _objDTE, creaLog);
                    }
                    catch (Exception exobj)
                    {
                        throw new Exception("XML no válido (" + exobj.Message + ")");
                    }

                    tipdte = Convert.ToString(_objDTE.Documento.Encabezado.IdDoc.TipoDTE);
                    folio = Convert.ToString(_objDTE.Documento.Encabezado.IdDoc.Folio);
                    fechemis = _objDTE.Documento.Encabezado.IdDoc.FchEmis;
                    rutemis = _objDTE.Documento.Encabezado.Emisor.RUTEmisor;
                    razonsoc = _objDTE.Documento.Encabezado.Emisor.RznSoc;
                    acteco = _objDTE.Documento.Encabezado.Emisor.Acteco;
                    rutrecep = _objDTE.Documento.Encabezado.Receptor.RUTRecep;
                    razonsocrecep = _objDTE.Documento.Encabezado.Receptor.RznSocRecep;
                    mntneto = _objDTE.Documento.Encabezado.Totales.MntNeto;
                    mnttotal = _objDTE.Documento.Encabezado.Totales.MntTotal;
                    mntiva = _objDTE.Documento.Encabezado.Totales.IVA;
                    fechvenc = _objDTE.Documento.Encabezado.IdDoc.FchVenc;
                    dvrtrcp = rutrecep.Substring(rutrecep.Length - 1, 1);
                    rtrcpdv = rutrecep.Substring(0, rutrecep.Length - 2);
                    dvrtmsr = rutemis.Substring(rutemis.Length - 1, 1);
                    rtmsrdv = rutemis.Substring(0, rutemis.Length - 2);

                    //Estudio de Referencia OC
                    if (_objDTE.Documento.Referencia != null)
                    {
                        foreach (FEX.CL.Esquema.Referencia item in _objDTE.Documento.Referencia)
                        {
                            if (item.TpoDocRef == "801")
                            {
                                aplicaRefOC = true;
                                break;
                            }
                        }
                    }
                }
                else if (strLocal == "EnvioDTE")
                {

                    FEX.CL.Esquema.EnvioDTE _objEnvioDTE = new FEX.CL.Esquema.EnvioDTE();
                    string xml = objXML.InnerXml;
                    if (!xml.Contains("xmlns=\"http://www.sii.cl/SiiDte"))
                    {
                        xml = xml.Replace("<DTE version=\"1.0\">", "<DTE xmlns=\"http://www.sii.cl/SiiDte\" version =\"1.0\">");
                    }

                    try
                    {
                        _objEnvioDTE = (FEX.CL.Esquema.EnvioDTE)Deserialize(xml, _objEnvioDTE, creaLog);
                    }
                    catch (Exception exobj)
                    {
                        throw new Exception("XML no válido (" + exobj.Message + ")");
                    }

                    tipdte = Convert.ToString(_objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.IdDoc.TipoDTE);
                    folio = Convert.ToString(_objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.IdDoc.Folio);
                    fechemis = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.IdDoc.FchEmis;
                    rutemis = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Emisor.RUTEmisor;
                    razonsoc = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Emisor.RznSoc;
                    acteco = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Emisor.Acteco;
                    rutrecep = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Receptor.RUTRecep;
                    razonsocrecep = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Receptor.RznSocRecep;
                    mntneto = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Totales.MntNeto;
                    mnttotal = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Totales.MntTotal;
                    mntiva = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.Totales.IVA;
                    fechvenc = _objEnvioDTE.SetDTE.DTE[0].Documento.Encabezado.IdDoc.FchVenc;
                    dvrtrcp = rutrecep.Substring(rutrecep.Length - 1, 1);
                    rtrcpdv = rutrecep.Substring(0, rutrecep.Length - 2);
                    dvrtmsr = rutemis.Substring(rutemis.Length - 1, 1);
                    rtmsrdv = rutemis.Substring(0, rutemis.Length - 2);

                    //Estudio de Referencia OC
                    if (_objEnvioDTE.SetDTE.DTE[0].Documento.Referencia != null)
                    {


                        foreach (FEX.CL.Esquema.Referencia item in _objEnvioDTE.SetDTE.DTE[0].Documento.Referencia)
                        {
                            if (item.TpoDocRef == "801")
                            {
                                aplicaRefOC = true;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " Problemas con el Contenido del Archivo XML ", creaLog, processname);
                }

                if (rutemis != null)
                {
                    string HasError, ErrorDescription;

                    string branchCode = string.Empty;
                    string referenceNumber = string.Empty;
                    string referenceCode = string.Empty;
                    string comments = string.Empty;
                    bool esDuplicado401 = false;
                    string msg401 = null;

                    //Envio DTE Recibido a Webservice de Integracion SGP
                    byte[] PDF = System.IO.File.ReadAllBytes(directoryPDF);
                    string archivoPDF = Convert.ToBase64String(PDF);
                    FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " Documento Recibido: " + ObjRecepcion.PathXML + " Deserializado Correctamente ", creaLog, processname);
                    FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " Enviando Documento Recibido: " + ObjRecepcion.PathXML + " a WebService " + RutaWS, creaLog, processname);
                    string retorno;
                    // Service ser = new global::Service(RutaWS);

                    var ser = new ServiceWithLogging(RutaWS)
                    {
                        DbServer = ExxisCore.DBServer,
                        LogObj = oFexLog,
                        CreaLog = creaLog,
                        ProcessName = processname
                    };




                    string logParametros = $@"
                    -> Parámetros enviados a DocumentInput:
                    ReceiverCode: {rutrecep}
                    SenderCode: {rutemis}
                    Number: {folio}
                    DocumentTypeCode: {tipdte}
                    Date: {fechemis}
                    ReceivedDate: {DateTime.Now}
                    DueDate: {fechvenc}
                    NetAmount: {mntneto}
                    TaxAmount: {mntiva}
                    FreeAmount: 0
                    DiscountAmount: 0
                    OtherTaxesAmount: 0
                    TotalAmount: {mnttotal}
                    BranchCode: (vacío)
                    ReferenceNumber: (vacío)
                    ReferenceCode: (vacío)
                    XML Length: {(objXML.InnerXml?.Length ?? 0)}
                    PDFbase64 Length: {(archivoPDF?.Length ?? 0)}
                    FlowCode: {(aplicaRefOC ? 2 : 1)}
                    Comments: (vacío)
                    SourceData: 1
                    ";

                    FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, logParametros, creaLog, processname);

                    retorno = ser.DocumentInput(
                    rutrecep ?? string.Empty,
                    rutemis ?? string.Empty,
                    folio ?? string.Empty,
                    tipdte ?? string.Empty,
                    fechemis ?? string.Empty,
                    DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                    fechvenc ?? string.Empty,
                    Convert.ToDecimal(mntneto),
                    Convert.ToDecimal(mntiva),
                    0, 0, 0,
                    Convert.ToDecimal(mnttotal),
                    branchCode ?? string.Empty,
                    referenceNumber ?? string.Empty,
                    referenceCode ?? string.Empty,
                    objXML.InnerXml ?? string.Empty,
                    archivoPDF ?? string.Empty,
                    aplicaRefOC ? (short)2 : (short)1,
                    comments ?? string.Empty,
                    "1");

                    if (string.IsNullOrEmpty(retorno) && !string.IsNullOrEmpty(ser.LastSoapResponse))
                    {
                        try
                        {
                            var xml = System.Xml.Linq.XDocument.Parse(ser.LastSoapResponse);
                            var resultNode = xml.Descendants().FirstOrDefault(x => x.Name.LocalName == "DocumentInputResult");
                            if (resultNode != null)
                            {
                                retorno = System.Net.WebUtility.HtmlDecode(resultNode.Value);
                                FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(
                                    ExxisCore.DBServer, oFexLog,
                                    $"Retorno obtenido del SOAP Response: {retorno}",
                                    creaLog, processname
                                );
                            }
                        }
                        catch (Exception ex)
                        {
                            FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(
                                ExxisCore.DBServer, oFexLog,
                                $" No se pudo parsear el SOAP Response: {ex.Message}",
                                creaLog, processname
                            );
                        }
                    }

                    try
                    {
                        var xml = System.Xml.Linq.XDocument.Parse(retorno);

                        string hasError = xml.Descendants("HasError").FirstOrDefault()?.Value;
                        string errorCode = xml.Descendants("ErrorCode").FirstOrDefault()?.Value;
                        string errorDesc = xml.Descendants("ErrorDescription").FirstOrDefault()?.Value;

                        if (hasError == "True" && errorCode == "401")
                        {
                            esDuplicado401 = true;
                            msg401 = errorDesc;
                        }
                    }
                    catch (Exception ex)
                    {
                        FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(
                            ExxisCore.DBServer, oFexLog,
                            $"Error parseando retorno XML: {ex.Message}",
                            creaLog, processname
                        );
                    }

                    if (esDuplicado401)
                    {
                        HasError = "Y";
                        ErrorDescription = "Duplicado detectado SGP (401)";

                        List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam2 = new List<DBHelper.FEX.DBHelper.Parametro>();
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@IdFexCompany", typeof(int), ObjCompany.IdFexCompany, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@EstadoInt", typeof(string), HasError, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@DescInt", typeof(string), ErrorDescription, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@Folio", typeof(int), folio, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@TpoDTE", typeof(int), tipdte, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@RutEmisor", typeof(string), rutemis, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@Contador", typeof(int), Contador, false));

                        ExxisCore.DBServer.BaseDatos = ObjCompany.DbName;
                        ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                        FEX.Core.Access.FEXDataAccess.DBHelper.EjecutarProcedimiento(ExxisCore.DBServer, "EXX_FE_DOCUMENTOS_REC_UPDATE_Integracion(?,?,?,?,?,?,?)", lstParam2, false);
                        ExxisCore.DBServer.BaseDatos = ObjLicencia.CompanyDB;
                        ExxisConex.VerificaConexionDB(ExxisCore.DBServer);

                        FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, "WS devolvió 401 (duplicado). Marcado para NO reenviar. Detalle: " + ErrorDescription, creaLog, processname);

                        return;
                    }


                    FEX.CL.ServicioRecepcion.Entidad.ResultService _objResult = new FEX.CL.ServicioRecepcion.Entidad.ResultService();
                    _objResult = (FEX.CL.ServicioRecepcion.Entidad.ResultService)Deserialize(retorno, _objResult, creaLog);
                    //Respuesta Webservice y Registro del Estado
                    if (_objResult != null)
                    {

                        if (Convert.ToBoolean(_objResult.HasError))
                        {
                            HasError = "N";
                            ErrorDescription = _objResult.ErrorDescription;
                            FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " No Se Integro el Documento Recibido: " + ObjRecepcion.PathXML + " debido al siguiente Error: " + ErrorDescription, creaLog, processname);
                        }
                        else
                        {
                            HasError = "Y";
                            ErrorDescription = " Se Integro Correctamente";
                            FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, "El Documento Recibido: " + ObjRecepcion.PathXML + ErrorDescription, creaLog, processname);
                        }
                        bool SP;
                        string ErrorCode = _objResult.ErrorCode;
                        string ResultDate = _objResult.ResultDate;
                        List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam2 = new List<DBHelper.FEX.DBHelper.Parametro>();
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@IdFexCompany", typeof(int), ObjCompany.IdFexCompany, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@EstadoInt", typeof(string), HasError, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@DescInt", typeof(string), ErrorDescription, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@Folio", typeof(int), folio, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@TpoDTE", typeof(int), tipdte, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@RutEmisor", typeof(string), rutemis, false));
                        lstParam2.Add(new DBHelper.FEX.DBHelper.Parametro("@Contador", typeof(int), Contador, false));

                        ExxisCore.DBServer.BaseDatos = ObjCompany.DbName;
                        ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                        SP = FEX.Core.Access.FEXDataAccess.DBHelper.EjecutarProcedimiento(ExxisCore.DBServer, "EXX_FE_DOCUMENTOS_REC_UPDATE_Integracion(?,?,?,?,?,?,?)", lstParam2, false);
                        ExxisCore.DBServer.BaseDatos = ObjLicencia.CompanyDB;
                        ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                        if (SP)
                        {
                            FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " Estado de Integración del Documento Recibido Registrado Exitosamente ", creaLog, processname);
                        }
                    }
                    else
                    {
                        FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, "No Se Registro Respuesta Luego de Enviado El Documento Recibido: " + ObjRecepcion.PathXML + " a WebService " + RutaWS, creaLog, processname);
                    }
                }
            }
            catch (Exception ex)
            {
                FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, "Ocurrio un Problema al Enviar el Documento Recibido: " + ObjRecepcion.PathXML + " a WebService " + RutaWS + "Error: " + ex.Message, creaLog, processname);
                //throw;
            }
        }


        //Funcion Recibe XML a Deserializar
        public static object Deserialize(string _StrXML, object _Object, bool creaLog)
        {
            try
            {
                using (System.IO.Stream oInStream = new System.IO.MemoryStream())
                {
                    UTF8Encoding enc = new UTF8Encoding();
                    byte[] arrBytData = enc.GetBytes(_StrXML);
                    oInStream.Write(arrBytData, 0, arrBytData.Length);
                    oInStream.Seek(0, System.IO.SeekOrigin.Begin);
                    XmlSerializer x = new XmlSerializer(_Object.GetType());
                    StreamReader objStreamReader = new StreamReader(oInStream);
                    _Object = x.Deserialize(objStreamReader);
                    objStreamReader.Close();
                    oInStream.Close();
                }
            }
            catch (Exception ex)
            {
                FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, "Ocurrio un Problema al Deserializar el Documento Recibido XML, Error: " + ex.Message + "  " + ex.InnerException, creaLog, processname);
                return null;
            }
            return _Object;
        }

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

        #region "Logica Run"

        public static void Run(bool creaLog)
        {
            try
            {
                ExxisCore = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                ExxisConex = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCore.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();

                string directoryLicen = Application.StartupPath + "\\Licencia.ini";
                ObjLicencia = ClsLicencias.ObtenerLicencia(directoryLicen);
                ObjLicencia.CompanyDB = "FEX_PE";
                ObjLicencia.Server = "192.168.16.40:30015";
                ObjLicencia.FecFin = "2026-12-31"; // futura para que no venza
                ObjLicencia.Cliente = "EMPRESA PRUEBA";
                ObjLicencia.UsuarioBasedatos = "EXS_AJARA_PE";
                ObjLicencia.PassUsuarioBasedatos = "Ele.ctro36!!";
                ObjLicencia.LicVigente = true;

                if (ObjLicencia.LicVigente == false)
                    return;
                //'Parametros de conexion
                ExxisCore.DBServer.BaseDatos = ObjLicencia.CompanyDB;
                ExxisCore.DBServer.BaseDatosFex = ObjLicencia.CompanyDB;
                ExxisCore.DBServer.Servidor = ObjLicencia.Server;
                ExxisCore.DBServer.Usuario = ObjLicencia.UsuarioBasedatos;
                ExxisCore.DBServer.Pass = ObjLicencia.PassUsuarioBasedatos;
                ExxisCore.DBServer.DriverConex = ObjLicencia.DriverConex;
                ExxisCore.DBServer.sDbServerType = ObjLicencia.DbServerType;
                ExxisConex.VerificaConexionDB(ExxisCore.DBServer);

                //Compañias Activas Chile
                lstCompany = FEXCOMPANYComponent.ListarCompanyActivasPorPais(ExxisCore.DBServer, "PE");
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Cargando Configuracion FEX ", NombreLogServ, RutaLogServ, creaLog);
                ConfgFex = new FEX.Core.Dominio.FEXCONFG();
                ConfgFex = FEXCONFGComponent.ObtenerPorID(ExxisCore.DBServer, 1);
                FEX.Core.Dominio.FEXCOMPANY CompanyFex;
                if (lstCompany.Rows.Count > 0)
                {
                    try
                    {
                        Utilidades.Log(DateTime.Now + " Componente : " + processname + " Listando " + lstCompany.Rows.Count.ToString() + " Compañias ", NombreLogServ, RutaLogServ, creaLog);
                        foreach (DataRow row in lstCompany.Rows)
                        {
                            try
                            {
                                if (row["dbName"].ToString() == "PE_SEMILLA_TST_11")
                                {
                                    ExxisCore.DBServer.BaseDatos = ExxisCore.DBServer.BaseDatosFex;
                                    ExxisConex.VerificaConexionDB(ExxisCore.DBServer);

                                    Utilidades.Log(DateTime.Now + " Componente : " + processname + " Cargando datos Company Id : " + row["IdFexCompany"].ToString(), NombreLogServ, RutaLogServ, creaLog);
                                    CompanyFex = new FEX.Core.Dominio.FEXCOMPANY();
                                    CompanyFex = FEXCOMPANYComponent.ObtenerPorID(ExxisCore.DBServer, Convert.ToInt32(row["IdFexCompany"].ToString()));
                                    //  string rangooo = CompanyFex.Diccionario.getValor("LOTE");
                                    FEXVARIABLES FxVariable = FEXVARIABLESComponent.ObtenerPorCodigoIdFexCompany(ExxisCore.DBServer, "RUTAWS", Convert.ToInt32(row["IdFexCompany"].ToString()));
                                    string RutaWS = FxVariable.Valor;
                                    FxVariable = FEXVARIABLESComponent.ObtenerPorCodigoIdFexCompany(ExxisCore.DBServer, "LOTE", Convert.ToInt32(row["IdFexCompany"].ToString()));
                                    string rango = FxVariable.Valor;
                                    rango = "1";
                                    FxVariable = null;

                                    //Recupera Documentos Recibidos No Integrados a SGP
                                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<DBHelper.FEX.DBHelper.Parametro>();
                                    lstParam.Add(new DBHelper.FEX.DBHelper.Parametro("@IdFexCompany", typeof(int), CompanyFex.IdFexCompany, false));
                                    lstParam.Add(new DBHelper.FEX.DBHelper.Parametro("@EstadoInt", typeof(string), "N", false));
                                    lstParam.Add(new DBHelper.FEX.DBHelper.Parametro("@Rango", typeof(int), rango, false));
                                    ExxisCore.DBServer.BaseDatos = CompanyFex.DbName;
                                    ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                                    DataTable dt = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCore.DBServer, "EXX_FE_DOCUMENTOS_REC_Obtener(?,?,?)", lstParam, false);

                                    if (dt.Rows.Count == 0)
                                    {
                                        oFexLog = new FEXLOG();
                                        oFexLog.TipoLog = "SYS";
                                        oFexLog.DbName = ObjLicencia.CompanyDB;
                                        oFexLog.BranchID = CompanyFex.BranchID;
                                        oFexLog.ProcesoLog = processname;
                                        oFexLog.Docentry = Convert.ToInt32(null);
                                        oFexLog.ObjectType = null;
                                        oFexLog.Docsubtype = null;
                                        oFexLog.CodigoEntidad = null;
                                        oFexLog.FechaLog = DateTime.Now.ToString();
                                        ExxisCore.DBServer.BaseDatos = ObjLicencia.CompanyDB;
                                        ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                                        FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " No Se Encontraron Documentos Recibidos a Integrar, Por lo Que el Proceso Finalizará", creaLog, processname);
                                    }
                                    else
                                    {
                                        foreach (DataRow item in dt.Rows)
                                        {
                                            if (dt.Rows.Count > 0)
                                            {
                                                //# Region "Registro LOG"
                                                oFexLog = new FEXLOG();
                                                oFexLog.TipoLog = "SYS";
                                                oFexLog.DbName = ObjLicencia.CompanyDB;
                                                oFexLog.BranchID = CompanyFex.BranchID;
                                                oFexLog.ProcesoLog = processname;
                                                oFexLog.Docentry = Convert.ToInt32(item["U_EXX_FE_DocEntry"]);
                                                oFexLog.ObjectType = item["U_EXX_FE_ObjType"].ToString();
                                                oFexLog.Docsubtype = null;
                                                oFexLog.CodigoEntidad = item["U_EXX_FE_TpoDTE"].ToString();
                                                oFexLog.FechaLog = DateTime.Now.ToString();
                                                //#End Region
                                                ExxisCore.DBServer.BaseDatos = CompanyFex.DbName;
                                                ExxisConex.VerificaConexionDB(ExxisCore.DBServer);
                                                FEX.CL.Core.Componentes.DTERecepcion ClssRecep = new Core.Componentes.DTERecepcion(ExxisCore);
                                                FEX.CL.Core.Entidad.DTERecepcion ObjRecepcion = new DTERecepcion(ExxisCore);
                                                ObjRecepcion.Code = item["Code"].ToString();
                                                ObjRecepcion.DocEntry = item["U_EXX_FE_DocEntry"].ToString();
                                                ObjRecepcion.ObjType = item["U_EXX_FE_ObjType"].ToString();
                                                ObjRecepcion.BaseRef = item["U_EXX_FE_BaseRef"].ToString();
                                                ObjRecepcion.TipoDTE = item["U_EXX_FE_TpoDTE"].ToString();
                                                ObjRecepcion = ClssRecep.getDTERecepcion(ObjRecepcion);
                                                string cont = item["U_EXX_FE_Cont"].ToString();
                                                int Contador = Convert.ToInt32(cont) + 1;
                                                //    ExxisCore.DBServer.BaseDatos = ObjLicencia.CompanyDB;
                                                //  ExxisConex.VerificaConexionDB(ExxisCore.DBServer);

                                                if (ObjRecepcion != null)
                                                {

                                                    string salida;
                                                    FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(ExxisCore.DBServer, oFexLog, " Iniciando Recuperacion del Documento Recibido Para Integrar ", creaLog, processname, out salida);
                                                    //Utilidades.Log(DateTime.Now + " Componente : " + processname + " salida:  " + salida + " Compañias ", NombreLogServ, RutaLogServ, creaLog);

                                                    deserializarXML(CompanyFex, ObjRecepcion, RutaWS, creaLog, Contador);
                                                }
                                                else
                                                {
                                                    //error en la recuperacion
                                                    break;
                                                }

                                            }

                                        }
                                    }

                                    CompanyFex = null;
                                    oFexLog = null;
                                }
                            }
                            catch (Exception _ex)
                            {
                                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Error al Procesar Company : " + row["IdFexCompany"].ToString() + " Detalle : " + _ex.Message, NombreLogServ, RutaLogServ, creaLog);
                                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Informacion Recuperada", NombreLogServ, RutaLogServ, creaLog);
                                Utilidades.Log(DateTime.Now + " Componente : " + processname + " BaseDatos : " + ExxisCore.DBServer.BaseDatos, NombreLogServ, RutaLogServ, creaLog);
                                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Servidor : " + ExxisCore.DBServer.Servidor, NombreLogServ, RutaLogServ, creaLog);
                                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Usuario : " + ExxisCore.DBServer.Usuario, NombreLogServ, RutaLogServ, creaLog);
                                Utilidades.Log(DateTime.Now + " Componente : " + processname + " DriverConex : " + ExxisCore.DBServer.DriverConex, NombreLogServ, RutaLogServ, creaLog);
                                Utilidades.Log(DateTime.Now + " Componente : " + processname + " sDbServerType : " + ExxisCore.DBServer.sDbServerType, NombreLogServ, RutaLogServ, creaLog);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Mensaje " + ex.Message, NombreLogServ, RutaLogServ, creaLog);
                        Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Catch " + ex.ToString(), NombreLogServ, RutaLogServ, creaLog);
                    }
                }

            }
            catch (Exception ex)
            {
                errors++;
                Log(Utilidades.FormatException(ex));

                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Mensaje " + ex.Message, NombreLogServ, RutaLogServ, creaLog);
                Utilidades.Log(DateTime.Now + " Componente : " + processname + " Proceso de Servicio con error Catch " + ex.ToString(), NombreLogServ, RutaLogServ, creaLog);
            }
        }

        private static void Log(string mensaje, bool insertDate = false)
        {
            if (insertDate)
                _strLog = _strLog + DateTime.Now.ToString("") + " - " + mensaje;
            else
                _strLog = _strLog + "\n" + mensaje;

        }

        #endregion
    }
}

