using ElectronicBilling.Models;
using ElectronicBilling.ViewModels;
using System.Numerics;
using System.Xml.Serialization;
using System.Xml;
using FECodigos;
using CommonHelp.DataBase;
using System.Net.NetworkInformation;
using CommonHelp.Helpers;
using FECompraVenta;
using Newtonsoft.Json;
using FEAF = FEAjustesFactura;
using FEOperaciones;
using FESincronizacion;
using ElectronicBilling.Models.SinModels;
using ElectronicBilling.ViewModels.ServiceViewModels;
using ElectronicBilling.ViewModels.Settings;
using ElectronicBilling.ViewModels.SinViewModels;
using ElectronicBilling.ViewModels.DTOs;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ElectronicBilling
{
    public interface IElectronicBillingService
    {
        string GenerateCuf(CufParamsVM cufVM);
        Task<respuestaCufd> GetCufdAsync(CufdParamsVM parameters);
        Task<respuestaCuis> GetCuisAsync(CuisParamsVM parameter);
        Task<respuestaConsultaPuntoVenta> GetPosListAsync(int branchCode, string cuis);
        Task<respuestaCierrePuntoVenta> PosClosureAsync(BaseParamsVM baseParams, string cuis);
        Task<respuestaRegistroPuntoVenta> PosRegisterAsync(PosRegisterParamsVM posParams, string cuis);
        Task<bool> CheckInternetConnectionIsAliveAsync();
        Task<object> SyncCatalogs(SyncCatalogServiceParamsVM syncCatalogParameters);


        /*************************** EVENTS  ****************************************/
        Task<PackageAsyncResponseDTO> SendOfflineInvoicesPackage(ElectronicInvoicesPackageServiceParamsVM packageParams);
        Task<respuestaRecepcion> ValidateInvoicesPackage(ElectronicInvoicesPackageValidationServiceParamsVM packageParams);
        Task<respuestaListaEventos> RegisterEventAsync(RegisterSignificantEventServiceParamsVM eventParams);
        Task<respuestaListaEventos> EventConsultationAsync(EventServiceParamsVM eventParams);


        /****************** ELECTRONIC INVOICE **************************************/
        Task<InvoiceSyncResponseDTO> SignInvoiceAsync(GenerateInvoiceParamsVM invoiceParameters, SynchronizationMode synchronize = SynchronizationMode.Synchronize);
        Task<respuestaRecepcion> CanceledInvoice(CanceledInvoiceServiceParamsVM canceledInvoiceParams);
        Task<respuestaRecepcion> RevertCanceledInvoice(RevertCanceledInvoiceServiceParamsVM revertCanceledInvoiceParams);

       
        /****************** ADJUST DOCUMENT **************************************/
        Task<AdjustDocumentSyncResponseDTO> GenerateAdjustDocumentAsync(ElectronicInvoice electronicInvoice, GenerateAdjustDocumentServiceParamsVM adjustDocumentParameters);
        Task<FEAF.respuestaRecepcion> CanceledAdjustDocument(CanceledAdjustDocumentServiceParamsVM canceledAdjustDocumentParams);
        Task<FEAF.respuestaRecepcion> RevertCanceledAdjustDocument(RevertCanceledAdjustDocumentServiceParamsVM revertCanceledAdjustDocumentParams);

    }

    public class ElectronicBillingService : IElectronicBillingService
    {
        private ElectronicBillingSettingsVM _settings;
        private readonly SINService _siatService;

        public ElectronicBillingService(ElectronicBillingSettingsVM settings) {
            _settings = settings;
            _siatService = new SINService();
        }


        /************************************************** COMMON SETTINGS **********************************************************************/
        
        public async Task<bool> CheckSinServiceIsOnlineAsync()
        {
            try
            {
                var ebCompraVentaClient = _siatService.GetInstanceCompraVenta(_settings.SinToken, _settings.ElectronicBillingServiceURL);
                FECompraVenta.respuestaComunicacion response = (await ebCompraVentaClient.verificarComunicacionAsync(new FECompraVenta.verificarComunicacion())).@return;
                return response.transaccion;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CheckInternetConnectionIsAliveAsync()
        {
            try
            {
                Ping myPing = new Ping();
                string host = "google.com";
                byte[] buffer = new byte[32];
                int timeout = 1000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = await myPing.SendPingAsync(host, timeout, buffer, pingOptions);
                return reply.Status == IPStatus.Success;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool CheckInternetConnectionIsAlive()
        {
            try
            {
                Ping myPing = new Ping();
                string host = "google.com";
                byte[] buffer = new byte[32];
                int timeout = 1000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                return reply.Status == IPStatus.Success;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public string CalculaDigitoMod11(string dado, int numDig, int limMult, bool x10)
        {
            int mult, soma, i, n, dig;
            if (!x10)
            {
                numDig = 1;
            }
            for (n = 1; n <= numDig; n++)
            {
                soma = 0;
                mult = 2;
                for (i = dado.Length - 1; i >= 1; i--)
                {
                    soma += mult * int.Parse(dado.Substring(i, 1));

                    if (++mult > limMult)
                    {
                        mult = 2;
                    }
                }
                if (x10)
                {
                    dig = soma * 10 % 11 % 10;
                }
                else
                {
                    dig = soma % 11;
                }
                if (dig == 10)
                {
                    dado
                     += "1";
                }
                if (dig == 11)
                {
                    dado
                     += "0";
                }
                if (dig < 10)
                {
                    dado += dig;
                }
            }
            return dado.Substring(dado.Length - numDig, 1);
        }

        private string GetRandomLegend()
        {
            string[] legendsArray = _settings.BillingLegends.Trim('"').Split(new string[] { "\", \"" }, StringSplitOptions.None);
            Random rnd = new Random();
            return legendsArray[rnd.Next(legendsArray.Length)].Trim();
        }

        public string GenerateCuf(CufParamsVM cufVM)
        {
            string cadena = "";
            cadena += cufVM.Nit.ToString("D13");
            cadena += cufVM.Fecha;
            cadena += cufVM.Sucursal.ToString("D4");
            cadena += cufVM.Modalidad;
            cadena += cufVM.Emision;
            cadena += cufVM.TipoFactura;
            cadena += cufVM.TipoDocSector.ToString("D2");
            cadena += cufVM.NumeroFactura.ToString("D10");
            cadena += cufVM.Pos.ToString("D4");

            string mod11 = CalculaDigitoMod11(cadena, 1, 9, false);
            cadena += mod11;

            BigInteger cuf = BigInteger.Parse(cadena);
            return cuf.ToString("X");
        }


        /************************************************** OTHER OPERATIONS **********************************************************************/

        public async Task<respuestaRegistroPuntoVenta> PosRegisterAsync(PosRegisterParamsVM posParams, string cuis)
        {
            registroPuntoVenta solicitud = new registroPuntoVenta();
            solicitud.SolicitudRegistroPuntoVenta = new solicitudRegistroPuntoVenta();
            solicitud.SolicitudRegistroPuntoVenta.nit = _settings.CompanyNit;
            solicitud.SolicitudRegistroPuntoVenta.codigoAmbiente = _settings.EnvironmentType;
            solicitud.SolicitudRegistroPuntoVenta.codigoSistema = _settings.SystemCode;
            solicitud.SolicitudRegistroPuntoVenta.codigoModalidad = _settings.BillingModality;
            solicitud.SolicitudRegistroPuntoVenta.codigoSucursal = posParams.BranchCode;
            solicitud.SolicitudRegistroPuntoVenta.descripcion = posParams.PosDescription;
            solicitud.SolicitudRegistroPuntoVenta.nombrePuntoVenta = posParams.PosName;
            solicitud.SolicitudRegistroPuntoVenta.codigoSucursal = posParams.BranchCode;
            solicitud.SolicitudRegistroPuntoVenta.cuis = cuis;
            solicitud.SolicitudRegistroPuntoVenta.codigoTipoPuntoVenta = 2;  //2. Punto Venta Ventanilla de Cobranza

            var ebSincronizacionClient = _siatService.GetInstanceOperaciones(_settings.SinToken, _settings.OperationServiceURL);
            registroPuntoVentaResponse ebSyncResponse = await ebSincronizacionClient.registroPuntoVentaAsync(solicitud);
            return ebSyncResponse.RespuestaRegistroPuntoVenta;
        }

        public async Task<respuestaConsultaPuntoVenta> GetPosListAsync(int branchCode, string cuis)
        {
            consultaPuntoVenta solicitud = new consultaPuntoVenta();
            solicitud.SolicitudConsultaPuntoVenta = new solicitudConsultaPuntoVenta();
            solicitud.SolicitudConsultaPuntoVenta.nit = _settings.CompanyNit;
            solicitud.SolicitudConsultaPuntoVenta.codigoAmbiente = _settings.EnvironmentType;
            solicitud.SolicitudConsultaPuntoVenta.codigoSistema = _settings.SystemCode;
            solicitud.SolicitudConsultaPuntoVenta.codigoSucursal = branchCode;
            solicitud.SolicitudConsultaPuntoVenta.cuis = cuis;

            var ebOperatios = _siatService.GetInstanceOperaciones(_settings.SinToken, _settings.OperationServiceURL);
            consultaPuntoVentaResponse response = await ebOperatios.consultaPuntoVentaAsync(solicitud);
            return response.RespuestaConsultaPuntoVenta;
        }

        public async Task<respuestaCierrePuntoVenta> PosClosureAsync(BaseParamsVM baseParams, string cuis)
        {

            cierrePuntoVenta solicitud = new cierrePuntoVenta();
            solicitud.SolicitudCierrePuntoVenta = new solicitudCierrePuntoVenta();
            solicitud.SolicitudCierrePuntoVenta.nit = _settings.CompanyNit;
            solicitud.SolicitudCierrePuntoVenta.codigoAmbiente = _settings.EnvironmentType;
            solicitud.SolicitudCierrePuntoVenta.codigoSistema = _settings.SystemCode;
            solicitud.SolicitudCierrePuntoVenta.codigoSucursal = baseParams.BranchCode;
            solicitud.SolicitudCierrePuntoVenta.codigoPuntoVenta = baseParams.PosCode;
            solicitud.SolicitudCierrePuntoVenta.cuis = cuis;

            var ebOperatios = _siatService.GetInstanceOperaciones(_settings.SinToken, _settings.OperationServiceURL);
            cierrePuntoVentaResponse response = await ebOperatios.cierrePuntoVentaAsync(solicitud);
            return response.RespuestaCierrePuntoVenta;
        }

        public async Task<respuestaCufd> GetCufdAsync(CufdParamsVM parameters)
        {
            cufd solicitud = new cufd();
            solicitud.SolicitudCufd = new solicitudCufd();
            solicitud.SolicitudCufd.nit = _settings.CompanyNit;
            solicitud.SolicitudCufd.codigoAmbiente = _settings.EnvironmentType;
            solicitud.SolicitudCufd.codigoModalidad = _settings.BillingModality;
            solicitud.SolicitudCufd.codigoPuntoVentaSpecified = parameters.PosCode != 0;
            solicitud.SolicitudCufd.codigoSistema = _settings.SystemCode;
            solicitud.SolicitudCufd.codigoSucursal = parameters.BranchCode;
            solicitud.SolicitudCufd.cuis = parameters.Cuis;
            solicitud.SolicitudCufd.codigoPuntoVenta = parameters.PosCode;

            var ebCodigosClient = _siatService.GetInstanceCodigos(_settings.SinToken, _settings.CodesServiceURL);
            cufdResponse response = await ebCodigosClient.cufdAsync(solicitud);
            return response.RespuestaCufd;
        }

        public async Task<respuestaCuis> GetCuisAsync(CuisParamsVM parameter)
        {
            cuis solicitud = new cuis();
            solicitud.SolicitudCuis = new solicitudCuis();
            solicitud.SolicitudCuis.codigoSistema = _settings.SystemCode;
            solicitud.SolicitudCuis.codigoModalidad = _settings.BillingModality;
            solicitud.SolicitudCuis.codigoAmbiente = _settings.EnvironmentType;
            solicitud.SolicitudCuis.codigoPuntoVentaSpecified = parameter.PosCode != 0;
            solicitud.SolicitudCuis.codigoSucursal = parameter.BranchCode;
            solicitud.SolicitudCuis.nit = _settings.CompanyNit;
            solicitud.SolicitudCuis.codigoPuntoVenta = parameter.PosCode;

            var ebCodigosClient = _siatService.GetInstanceCodigos(_settings.SinToken, _settings.CodesServiceURL);
            cuisResponse response = await ebCodigosClient.cuisAsync(solicitud);
            return response.RespuestaCuis;
        }

        public async Task<DateTime> GetDateSiat(BaseServiceParamsVM baseService)
        {
            try
            {
                var ebSyncCatalogClient = _siatService.GetInstanceSincronizacion(_settings.SinToken, _settings.SynchronizationServiceURL);
                sincronizarFechaHoraResponse respDate = await ebSyncCatalogClient.sincronizarFechaHoraAsync(new sincronizarFechaHora(new solicitudSincronizacion
                {
                    codigoAmbiente = _settings.EnvironmentType,
                    codigoSucursal = baseService.BranchCode,
                    codigoPuntoVenta = baseService.PosCode,
                    codigoPuntoVentaSpecified = baseService.HasPos,
                    codigoSistema = _settings.SystemCode,
                    cuis = baseService.Cuis,
                    nit = _settings.CompanyNit
                }));
                return DateTime.Parse(respDate.RespuestaFechaHora.fechaHora); 
            }
            catch (Exception)   {
                return DateTime.UtcNow.AddHours(2);
            }
        }

        public async Task<object> SyncCatalogs(SyncCatalogServiceParamsVM syncCatalogParameters)
        {
            var ebSyncCatalogClient = _siatService.GetInstanceSincronizacion(_settings.SinToken, _settings.SynchronizationServiceURL);
            solicitudSincronizacion request = new solicitudSincronizacion
            {
                codigoAmbiente = _settings.EnvironmentType,
                codigoPuntoVenta = syncCatalogParameters.PosCode,
                codigoPuntoVentaSpecified = syncCatalogParameters.HasPos,
                codigoSistema = _settings.SystemCode,
                codigoSucursal = syncCatalogParameters.BranchCode,
                cuis = syncCatalogParameters.Cuis,
                nit = _settings.CompanyNit
            };
            switch (syncCatalogParameters.CatalogCode)
            {
                case 1: //actividades                    
                    sincronizarActividadesResponse resp = await ebSyncCatalogClient.sincronizarActividadesAsync(new sincronizarActividades(request));
                    return resp.RespuestaListaActividades;
                case 2: //fecha  y hora
                    sincronizarFechaHoraResponse respDate = await ebSyncCatalogClient.sincronizarFechaHoraAsync(new sincronizarFechaHora(request));
                    return respDate.RespuestaFechaHora;
                case 3: //actividades documentos de sector
                    sincronizarListaActividadesDocumentoSectorResponse respAds = await ebSyncCatalogClient.sincronizarListaActividadesDocumentoSectorAsync(new sincronizarListaActividadesDocumentoSector(request));
                    return respAds.RespuestaListaActividadesDocumentoSector;
                case 4: //leyendas
                    sincronizarListaLeyendasFacturaResponse respL = await ebSyncCatalogClient.sincronizarListaLeyendasFacturaAsync(new sincronizarListaLeyendasFactura(request));
                    return respL.RespuestaListaParametricasLeyendas;
                case 5: //mensajes de servicios
                    sincronizarListaMensajesServiciosResponse respM = await ebSyncCatalogClient.sincronizarListaMensajesServiciosAsync(new sincronizarListaMensajesServicios(request));
                    return respM.RespuestaListaParametricas;
                case 6: //productos y servicios
                    sincronizarListaProductosServiciosResponse respP = await ebSyncCatalogClient.sincronizarListaProductosServiciosAsync(new sincronizarListaProductosServicios(request));
                    return respP.RespuestaListaProductos;
                case 7: //Eventos significativos
                    sincronizarParametricaEventosSignificativosResponse respEvent = await ebSyncCatalogClient.sincronizarParametricaEventosSignificativosAsync(new sincronizarParametricaEventosSignificativos(request));
                    return respEvent.RespuestaListaParametricas;
                case 8: //motivo anulacion
                    sincronizarParametricaMotivoAnulacionResponse respma = await ebSyncCatalogClient.sincronizarParametricaMotivoAnulacionAsync(new sincronizarParametricaMotivoAnulacion(request));
                    return respma.RespuestaListaParametricas;
                case 9: //pais origen
                    sincronizarParametricaPaisOrigenResponse resppo = await ebSyncCatalogClient.sincronizarParametricaPaisOrigenAsync(new sincronizarParametricaPaisOrigen(request));
                    return resppo.RespuestaListaParametricas;
                case 10: //tipo documento de identidad
                    sincronizarParametricaTipoDocumentoIdentidadResponse respdi = await ebSyncCatalogClient.sincronizarParametricaTipoDocumentoIdentidadAsync(new sincronizarParametricaTipoDocumentoIdentidad(request));
                    return respdi.RespuestaListaParametricas;
                case 11: //tipo documento de sector
                    sincronizarParametricaTipoDocumentoSectorResponse resposec = await ebSyncCatalogClient.sincronizarParametricaTipoDocumentoSectorAsync(new sincronizarParametricaTipoDocumentoSector(request));
                    return resposec.RespuestaListaParametricas;
                case 12: //tipo documento de emision
                    sincronizarParametricaTipoEmisionResponse respoer = await ebSyncCatalogClient.sincronizarParametricaTipoEmisionAsync(new sincronizarParametricaTipoEmision(request));
                    return respoer.RespuestaListaParametricas;
                case 13: //tipo documento de habitacion
                    sincronizarParametricaTipoHabitacionResponse respohab = await ebSyncCatalogClient.sincronizarParametricaTipoHabitacionAsync(new sincronizarParametricaTipoHabitacion(request));
                    return respohab.RespuestaListaParametricas;
                case 14: //tipo metodo de pago
                    sincronizarParametricaTipoMetodoPagoResponse resptm = await ebSyncCatalogClient.sincronizarParametricaTipoMetodoPagoAsync(new sincronizarParametricaTipoMetodoPago(request));
                    return resptm.RespuestaListaParametricas;
                case 15: //tipo de moneda
                    sincronizarParametricaTipoMonedaResponse respMo = await ebSyncCatalogClient.sincronizarParametricaTipoMonedaAsync(new sincronizarParametricaTipoMoneda(request));
                    return respMo.RespuestaListaParametricas;
                case 16: //tipo punto de venta
                    sincronizarParametricaTipoPuntoVentaResponse resptpos = await ebSyncCatalogClient.sincronizarParametricaTipoPuntoVentaAsync(new sincronizarParametricaTipoPuntoVenta(request));
                    return resptpos.RespuestaListaParametricas;
                case 17: //tipo factura
                    sincronizarParametricaTiposFacturaResponse respfact = await ebSyncCatalogClient.sincronizarParametricaTiposFacturaAsync(new sincronizarParametricaTiposFactura(request));
                    return respfact.RespuestaListaParametricas;
                case 18: //tipo unidad de medida
                    sincronizarParametricaUnidadMedidaResponse respomesu = await ebSyncCatalogClient.sincronizarParametricaUnidadMedidaAsync(new sincronizarParametricaUnidadMedida(request));
                    return respomesu.RespuestaListaParametricas;
                default:
                    return "No se Consulto ningun catalogo";
            }
        }


        /****************************************************** EVENTS  *********************************************************************************/
       
        public async Task<respuestaListaEventos> EventConsultationAsync(EventServiceParamsVM eventParams)
        {
            var ebSincronizacionClient = _siatService.GetInstanceOperaciones(_settings.SinToken, _settings.OperationServiceURL);
            consultaEventoSignificativoResponse slfSyncResponse = await ebSincronizacionClient.consultaEventoSignificativoAsync(new consultaEventoSignificativo(new solicitudConsultaEvento()
            {
                codigoAmbiente = _settings.EnvironmentType,
                codigoSistema = _settings.SystemCode,
                nit = _settings.CompanyNit,
                codigoSucursal = eventParams.BranchCode,
                codigoPuntoVenta = eventParams.PosCode,
                codigoPuntoVentaSpecified = eventParams.HasPos,
                cufd = eventParams.Cufd,
                cuis = eventParams.Cuis,
                fechaEvento = eventParams.EventDate
            }));
            return slfSyncResponse.RespuestaListaEventos;
        }

        public async Task<respuestaListaEventos> RegisterEventAsync(RegisterSignificantEventServiceParamsVM eventParams)
        {
            var ebSincronizacionClient = _siatService.GetInstanceOperaciones(_settings.SinToken, _settings.OperationServiceURL);
            registroEventoSignificativoResponse slfSyncResponse = await ebSincronizacionClient.registroEventoSignificativoAsync(new registroEventoSignificativo( new solicitudEventoSignificativo()
            {
                codigoAmbiente = _settings.EnvironmentType,
                codigoMotivoEvento = (int)eventParams.EventCode,
                codigoPuntoVenta = eventParams.PosCode,
                codigoPuntoVentaSpecified = eventParams.HasPos,
                codigoSistema = _settings.SystemCode,
                codigoSucursal = eventParams.BranchCode,
                cufd = eventParams.Cufd,
                cufdEvento = eventParams.CufdEvent,
                cuis = eventParams.Cuis,
                descripcion = eventParams.EventDescription,
                fechaHoraInicioEvento = eventParams.BeginDate,
                fechaHoraFinEvento = eventParams.EndDate,
                nit = _settings.CompanyNit
            }));
            return slfSyncResponse.RespuestaListaEventos;
        }

        public async Task<PackageAsyncResponseDTO> SendOfflineInvoicesPackage(ElectronicInvoicesPackageServiceParamsVM packageParams)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(baseDirectory, "InvoicePackage");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            byte[] packageBytes = CompressHelper.CreateGZipFileContent(packageParams.ZippedInvoices, folderPath);
            string packageHash = CryptographyHelper.ComputeCypherBase64Text(CryptographyHelper.HashSHA256(packageBytes));

            if (Directory.Exists(folderPath)) Directory.GetFiles(folderPath).ToList().ForEach(File.Delete);

            DateTime sendDate = await GetDateSiat(new BaseServiceParamsVM {
                BranchCode = packageParams.BranchCode,
                PosCode = packageParams.PosCode,
                Cuis = packageParams.Cuis
            });

            var ebCompraVentaClient = _siatService.GetInstanceCompraVenta(_settings.SinToken, _settings.ElectronicBillingServiceURL);

            var ebSyncResponse = await ebCompraVentaClient.recepcionPaqueteFacturaAsync(new recepcionPaqueteFactura(new solicitudRecepcionPaquete {
                codigoAmbiente = _settings.EnvironmentType,
                codigoSistema = _settings.SystemCode,
                codigoEmision = _settings.EmissionOffline,
                codigoModalidad = _settings.BillingModality,
                codigoDocumentoSector = _settings.DocumentSectorCode,
                tipoFacturaDocumento = _settings.InvoiceType,
                nit = _settings.CompanyNit,
                cufd = packageParams.Cufd,
                cuis = packageParams.Cuis,
                codigoPuntoVenta = packageParams.PosCode,
                codigoPuntoVentaSpecified = packageParams.HasPos,
                codigoSucursal = packageParams.BranchCode,
                archivo = packageBytes,
                fechaEnvio = sendDate.ToString("o").Substring(0, 23),
                hashArchivo = packageHash,
                cafc = packageParams.PackageParams.CafC ?? null,
                cantidadFacturas = packageParams.ZippedInvoices.Count(),
                codigoEvento = packageParams.PackageParams.EventConfirmationCode,
            }));

            PackageAsyncResponseDTO responseDTO = new PackageAsyncResponseDTO {
                InvoiceSyncResponse = ebSyncResponse.RespuestaServicioFacturacion
            };

            if (ebSyncResponse.RespuestaServicioFacturacion.transaccion) {
                responseDTO.InvoicePackage = new InvoiceOfflinePackage {
                    ReceptionCode = ebSyncResponse.RespuestaServicioFacturacion.codigoRecepcion,
                    InvoiceQuantity = packageParams.ZippedInvoices.Count(),
                    SendDate = sendDate,
                    BranchCode = packageParams.PackageParams.BranchCode,
                    PosCode = packageParams.PackageParams.PosCode
                }; ;
            }
        
            return responseDTO;
        }

        public async Task<respuestaRecepcion> ValidateInvoicesPackage(ElectronicInvoicesPackageValidationServiceParamsVM packageParams)
        {
            var ebCompraVentaClient = _siatService.GetInstanceCompraVenta(_settings.SinToken, _settings.ElectronicBillingServiceURL);
            var response = await ebCompraVentaClient.validacionRecepcionPaqueteFacturaAsync(new validacionRecepcionPaqueteFactura(new solicitudValidacionRecepcion
            {

                codigoAmbiente = _settings.EnvironmentType,
                codigoSistema = _settings.SystemCode,
                codigoEmision = _settings.EmissionOffline,
                codigoModalidad = _settings.BillingModality,
                codigoDocumentoSector = _settings.DocumentSectorCode,
                tipoFacturaDocumento = _settings.InvoiceType,
                nit = _settings.CompanyNit,
                codigoPuntoVenta = packageParams.PosCode,
                codigoPuntoVentaSpecified = packageParams.HasPos,
                codigoRecepcion = packageParams.ReceptionCode,
                codigoSucursal = packageParams.BranchCode,
                cufd = packageParams.Cufd,
                cuis = packageParams.Cuis,
            }));
            return response.RespuestaServicioFacturacion;
        }


        /************************************************** ELECTRONIC INVOICE **********************************************************************/

        public async Task<InvoiceSyncResponseDTO> SignInvoiceAsync(GenerateInvoiceParamsVM invoiceParameters, SynchronizationMode synchronize = SynchronizationMode.Synchronize)
        {
            var emissionDate = invoiceParameters.ElectronicInvoiceParams.Header.InvoiceDate ?? await GetDateSiat(new BaseServiceParamsVM {
                BranchCode = invoiceParameters.BranchCode,
                PosCode = invoiceParameters.PosCode,
                Cuis = invoiceParameters.Cuis
            });

            var invoiceXML = GetFacturaElectronicaCompraVentaModel(invoiceParameters, emissionDate);

            var documentInvoiceXML = SerializarXmlFactura(invoiceXML);
            var rsaParameters = CryptographyHelper.LoadPrivateKeyFromContent(_settings.PrivateKey);
            CryptographyHelper.SignXMLDocument(documentInvoiceXML, _settings.CertificateRequest, rsaParameters);
            var facturaXmlBytes = CryptographyHelper.GetBytesFromXmlDocument(documentInvoiceXML);
            var zipFile = CompressHelper.Zip(facturaXmlBytes);
            var signedDocument = CryptographyHelper.ComputeCypherBase64Text(zipFile);
            var hashedDocument = CryptographyHelper.ComputeCypherBase64Text(CryptographyHelper.HashSHA256(zipFile));
         
            var electronicInvoiceModelParams = new ElectronicInvoiceDTO
            {
                FacturaXML = invoiceXML,
                CufdControl = invoiceParameters.CufdControl,
                InvoiceDate = emissionDate,
                PaymentType = invoiceParameters.ElectronicInvoiceParams.Header.PaymentType,
                SignedDocument = signedDocument,
                DocumentSignature = hashedDocument,
                SurrId = invoiceParameters.ElectronicInvoiceParams.Header.SurrId,
                Email = invoiceParameters.ElectronicInvoiceParams.Header.Email,
                Phone = invoiceParameters.ElectronicInvoiceParams.Header.Phone
            };

            var response = new InvoiceSyncResponseDTO
            {
                ElectronicInvoice = GetElectronicInvoiceModel(electronicInvoiceModelParams)
            };

            if (synchronize != SynchronizationMode.DoNotSynchronize)
            {
                try
                {
                    solicitudRecepcionFactura request = new solicitudRecepcionFactura
                    {
                        hashArchivo = hashedDocument,
                        archivo = zipFile,
                        codigoAmbiente = _settings.EnvironmentType,
                        codigoDocumentoSector = _settings.DocumentSectorCode,
                        codigoEmision = _settings.Emission,
                        codigoModalidad = _settings.BillingModality,
                        codigoSistema = _settings.SystemCode,
                        codigoSucursal = invoiceParameters.BranchCode,
                        codigoPuntoVenta = invoiceParameters.PosCode,
                        codigoPuntoVentaSpecified = invoiceParameters.HasPos,
                        cufd = invoiceParameters.Cufd,
                        cuis = invoiceParameters.Cuis,
                        fechaEnvio = emissionDate.ToString("o").Substring(0, 23),
                        tipoFacturaDocumento = _settings.InvoiceType,
                        nit = _settings.CompanyNit
                    };

                    var ebCompraVentaClient = _siatService.GetInstanceCompraVenta(_settings.SinToken, _settings.ElectronicBillingServiceURL);
                    var ebSyncResponse = await ebCompraVentaClient.recepcionFacturaAsync(new recepcionFactura(request));

                    response.InvoiceSyncResponse = ebSyncResponse.RespuestaServicioFacturacion;

                    if (response.InvoiceSyncResponse.transaccion)
                    {
                        response.ElectronicInvoice.InvoiceStatusId = InvoiceStatus.Processed;
                        response.ElectronicInvoice.Legend =  GetRandomLegend();
                        response.ElectronicInvoice.SinReceptionCode = response.InvoiceSyncResponse.codigoRecepcion;
                    }
                    else
                    {
                        response.ElectronicInvoice.InvoiceStatusId = InvoiceStatus.Rejected;
                        response.ElectronicInvoice.ErrorCode = response.InvoiceSyncResponse.codigoEstado;
                        response.ElectronicInvoice.ErrorDescription = response.InvoiceSyncResponse.codigoDescripcion;
                        response.ElectronicInvoice.Legend = GetRandomLegend();

                        var errors = response.InvoiceSyncResponse.mensajesList
                            .Select(e => new ValidationError
                            {
                                Code = e.codigo,
                                Description = e.descripcion
                            }).ToList();

                        response.ElectronicInvoice.ValidationErrors = JsonHelper.Serialize(errors);
                    }
                }
                catch (Exception)
                {
                    if (synchronize == SynchronizationMode.Synchronize)
                        return await SignInvoiceAsync(invoiceParameters, SynchronizationMode.DoNotSynchronize);
                    else
                        response.ElectronicInvoice = null;
                }
            }
            else
            {
                response.ElectronicInvoice.Legend = GetRandomLegend();
                response.ElectronicInvoice.InvoiceStatusId = InvoiceStatus.Pending;
            }
            return response;
        }
        
        public async Task<respuestaRecepcion> CanceledInvoice(CanceledInvoiceServiceParamsVM canceledInvoiceParams)
        {
            var ebCompraVentaClient = _siatService.GetInstanceCompraVenta(_settings.SinToken, _settings.ElectronicBillingServiceURL);

            var ebSyncResponse = await ebCompraVentaClient.anulacionFacturaAsync(new anulacionFactura(new solicitudAnulacion
            {
                codigoAmbiente = _settings.EnvironmentType,
                codigoSistema = _settings.SystemCode,
                codigoDocumentoSector = _settings.DocumentSectorCode,
                tipoFacturaDocumento = _settings.InvoiceType,
                codigoEmision = _settings.Emission,
                codigoModalidad = _settings.BillingModality,
                nit = _settings.CompanyNit,
                codigoMotivo = (int)canceledInvoiceParams.ReasonCode,
                codigoPuntoVenta = canceledInvoiceParams.PosCode,
                codigoPuntoVentaSpecified = canceledInvoiceParams.HasPos,
                codigoSucursal = canceledInvoiceParams.BranchCode,
                cuf = canceledInvoiceParams.CufInvoiceToCancel,
                cufd = canceledInvoiceParams.Cufd,
                cuis = canceledInvoiceParams.Cuis
            }));

            return ebSyncResponse.RespuestaServicioFacturacion;
        }
        
        public async Task<respuestaRecepcion> RevertCanceledInvoice(RevertCanceledInvoiceServiceParamsVM revertCanceledInvoiceParams)
        {
            var ebCompraVentaClient = _siatService.GetInstanceCompraVenta(_settings.SinToken, _settings.ElectronicBillingServiceURL);

            var ebSyncResponse = await ebCompraVentaClient.reversionAnulacionFacturaAsync(new reversionAnulacionFactura(new solicitudReversionAnulacion
            {
                codigoAmbiente = _settings.EnvironmentType,
                codigoEmision = _settings.Emission,
                codigoModalidad = _settings.BillingModality,
                codigoSistema = _settings.SystemCode,
                nit = _settings.CompanyNit,
                codigoDocumentoSector = _settings.DocumentSectorCode,
                tipoFacturaDocumento = _settings.InvoiceType,
                codigoPuntoVenta = revertCanceledInvoiceParams.PosCode,
                codigoPuntoVentaSpecified = revertCanceledInvoiceParams.HasPos,
                codigoSucursal = revertCanceledInvoiceParams.BranchCode,
                cuf = revertCanceledInvoiceParams.CufInvoiceToRevertCanceled,
                cufd = revertCanceledInvoiceParams.Cufd,
                cuis = revertCanceledInvoiceParams.Cuis,
            }));

            return ebSyncResponse.RespuestaServicioFacturacion;
        }

        private ElectronicInvoice GetElectronicInvoiceModel(ElectronicInvoiceDTO dto)
        {
            var facturaCabecera = dto.FacturaXML.cabecera;

            var electronicInvoice = new ElectronicInvoice
            {
                SurrId = dto.SurrId,
                Cuf = facturaCabecera.cuf,
                CufD = facturaCabecera.cufd,
                CufDControl = dto.CufdControl,
                CustomerId = facturaCabecera.codigoCliente,
                DocumentNumber = facturaCabecera.numeroDocumento,
                DocumentNumberComplement = facturaCabecera.complemento,
                DocumentTypeId = facturaCabecera.codigoTipoDocumentoIdentidad,
                BillingEntity = facturaCabecera.nombreRazonSocial,
                InvoiceNumber = facturaCabecera.numeroFactura,
                InvoiceDate = dto.InvoiceDate,
                BranchCode = facturaCabecera.codigoSucursal,
                PosCode = facturaCabecera.codigoPuntoVenta,
                Amount = facturaCabecera.montoTotal,
                TaxableAmount = facturaCabecera.montoTotalSujetoIva,
                GiftCardAmount = facturaCabecera.montoGiftCard,
                DiscountAmount = facturaCabecera.descuentoAdicional,
                CurrencyTypeId = facturaCabecera.codigoMoneda,
                ExchangeRate = facturaCabecera.tipoCambio,
                CurrencyAmount = facturaCabecera.montoTotalMoneda,
                PaymentMethodId = facturaCabecera.codigoMetodoPago,
                PaymentTypeId = dto.PaymentType,
                CardNumber = facturaCabecera.numeroTarjeta,
                Legend = facturaCabecera.leyenda,
                PosUser = facturaCabecera.usuario,
                ExceptionCode = facturaCabecera.codigoExcepcion,
                CafC = facturaCabecera.cafc,
                DocumentSectorCode = facturaCabecera.codigoDocumentoSector,
                SignedDocument = dto.SignedDocument,
                DocumentSignature = dto.DocumentSignature,
                Email = dto.Email,
                Phone = dto.Phone,
                Qr = string.Format(_settings.QrURL, _settings.CompanyNit, facturaCabecera.cuf, facturaCabecera.numeroFactura, 2),
            };

            electronicInvoice.ElectronicInvoiceDetail = dto.FacturaXML.detalle
                .Select(detalle => new ElectronicInvoiceDetail
                {
                    ProductCode = detalle.codigoProducto,
                    ProductCodeSin = detalle.codigoProductoSin,
                    EconomicActivity = detalle.actividadEconomica,
                    Description = detalle.descripcion,
                    Quantity = detalle.cantidad,
                    MeasurementUnitId = detalle.unidadMedida,
                    Price = detalle.precioUnitario,
                    DiscountAmount = detalle.montoDescuento,
                    SubTotal = detalle.subTotal,
                    SerialNumber = detalle.numeroSerie,
                    ImeiNumber = detalle.numeroImei
                })
                .ToList();

            return electronicInvoice;
        }
      
        private facturaElectronicaCompraVenta GetFacturaElectronicaCompraVentaModel(GenerateInvoiceParamsVM invoiceParameters, DateTime date)
        {
            CufParamsVM gcuf = new CufParamsVM
            {
                Nit = _settings.CompanyNit,
                Fecha = date.ToString("yyyyMMddHHmmssfff"),
                Sucursal = invoiceParameters.ElectronicInvoiceParams.Header.BranchCode,
                Modalidad = _settings.BillingModality,
                Emision = _settings.Emission,
                TipoFactura = _settings.InvoiceType,
                TipoDocSector = _settings.DocumentSectorCode,
                NumeroFactura = invoiceParameters.InvoiceNumber,
                Pos = invoiceParameters.PosCode
            };

            string cuf = GenerateCuf(gcuf).TrimStart('0') + invoiceParameters.CufdControl;

            var facturaXML = new facturaElectronicaCompraVenta
            {
                schemaLocation = "facturaElectronicaCompraVenta.xsd",
                cabecera = new facturaElectronicaCompraVentaCabecera
                {
                    cufd = invoiceParameters.Cufd,
                    cuf = cuf,
                    numeroFactura = invoiceParameters.InvoiceNumber,
                    numeroTarjeta = invoiceParameters.ElectronicInvoiceParams.Header.CardNumber,
                    codigoCliente = invoiceParameters.ElectronicInvoiceParams.Header.CustomerId,
                    codigoMetodoPago = (int)invoiceParameters.ElectronicInvoiceParams.Header.PaymentMethod,
                    codigoMoneda = (int)invoiceParameters.ElectronicInvoiceParams.Header.CurrencyType,
                    codigoSucursal = invoiceParameters.ElectronicInvoiceParams.Header.BranchCode,
                    codigoPuntoVenta = invoiceParameters.ElectronicInvoiceParams.Header.PosCode,
                    codigoTipoDocumentoIdentidad = (int)(invoiceParameters.ElectronicInvoiceParams.Header.CustomerDocumentType ?? CustomerDocumentType.CI),
                    montoTotal = invoiceParameters.ElectronicInvoiceParams.Header.Amount,
                    montoTotalMoneda = invoiceParameters.ElectronicInvoiceParams.Header.Amount,
                    montoTotalSujetoIva = invoiceParameters.ElectronicInvoiceParams.Header.TaxableAmount,
                    descuentoAdicional = invoiceParameters.ElectronicInvoiceParams.Header.DiscountAmount,
                    montoGiftCard = invoiceParameters.ElectronicInvoiceParams.Header.GiftCardAmount,
                    nombreRazonSocial = invoiceParameters.ElectronicInvoiceParams.Header.BillingEntity,
                    numeroDocumento = invoiceParameters.ElectronicInvoiceParams.Header.CustomerDocumentNumber,
                    complemento = invoiceParameters.ElectronicInvoiceParams.Header.CustomerDocumentNumberComplement,
                    codigoExcepcion = invoiceParameters.ElectronicInvoiceParams.Header.ExceptionCode,
                    cafc = invoiceParameters.ElectronicInvoiceParams.Header.CafC,
                    usuario = invoiceParameters.ElectronicInvoiceParams.Header.UserCode,

                    nitEmisor = _settings.CompanyNit,
                    codigoDocumentoSector = (byte)_settings.DocumentSectorCode,
                    direccion = _settings.CompanyAddress,
                    municipio = _settings.CompanyCity,
                    razonSocialEmisor = _settings.BillingName,
                    telefono = _settings.CompanyPhone,
                    tipoCambio = _settings.ExchangeRate,
                    fechaEmision = new DateTime(date.Ticks).ToString("o"),
                    leyenda = GetRandomLegend()
                },
                detalle = invoiceParameters.ElectronicInvoiceParams.Details.Select(detalle => new facturaElectronicaCompraVentaDetalle
                {
                    actividadEconomica = _settings.EconomicActivity,
                    codigoProductoSin = _settings.ProductCodeSin,
                    cantidad = detalle.Quantity,
                    codigoProducto = detalle.ProductCode,
                    descripcion = detalle.Description,
                    montoDescuento = detalle.DiscountAmount,
                    precioUnitario = detalle.Price,
                    subTotal = detalle.SubTotal,
                    unidadMedida = (int)detalle.UnitMeasurement,
                    numeroSerie = detalle.SerialNumber,
                    numeroImei = detalle.ImeiNumber
                }).ToArray()
            };

            return facturaXML;
        }
      
        private XmlDocument SerializarXmlFactura(facturaElectronicaCompraVenta invoice)
        {
            XmlDocument doc = new XmlDocument();
            doc.PreserveWhitespace = true;
            using (MemoryStream stream = new MemoryStream())
            using (StreamWriter streamWriter = new StreamWriter(stream, System.Text.Encoding.UTF8))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(facturaElectronicaCompraVenta));
                serializer.Serialize(streamWriter, invoice);
                stream.Position = 0;
                doc.Load(stream);
            }
            return doc;
        }


        /************************************************** ADJUST DOCUMENT **********************************************************************/

        public async Task<AdjustDocumentSyncResponseDTO> GenerateAdjustDocumentAsync(ElectronicInvoice electronicInvoice, GenerateAdjustDocumentServiceParamsVM adjustDocumentParameters)
        {
            var emissionDate = await GetDateSiat(new BaseServiceParamsVM {
                BranchCode = adjustDocumentParameters.BranchCode,
                PosCode = adjustDocumentParameters.PosCode,
                Cuis = adjustDocumentParameters.Cuis
            });

            var adjustXML = GetNotaFiscalElectronicaCreditoDebitoModel(electronicInvoice, adjustDocumentParameters, emissionDate);
            var adjustDocumentXML = SerializarXMLNotaFiscal(adjustXML);

            var rsaParameters = CryptographyHelper.LoadPrivateKeyFromContent(_settings.PrivateKey);
            CryptographyHelper.SignXMLDocument(adjustDocumentXML, certificateRequestContent: _settings.CertificateRequest, rsaParameters);
            var facturaXmlBytes = CryptographyHelper.GetBytesFromXmlDocument(adjustDocumentXML);
            var zipFile = CompressHelper.Zip(facturaXmlBytes);
            var signedDocument = CryptographyHelper.ComputeCypherBase64Text(zipFile);
            var hashedDocument = CryptographyHelper.ComputeCypherBase64Text(CryptographyHelper.HashSHA256(zipFile));

            var adjustDocumentInvoiceModelParams = new AdjustDocumentDTO
            {
                NotaCreditoXML = adjustXML,
                CufdControl = adjustDocumentParameters.CufdControl,
                InvoiceDate = emissionDate,
                PaymentType = PaymentType.AdjustDocument,
                SignedDocument = signedDocument,
                DocumentSignature = hashedDocument,
                SurrId = electronicInvoice.Id.ToString(),
                Email = electronicInvoice.Email,
                Phone = electronicInvoice.Phone
            };

            var response = new AdjustDocumentSyncResponseDTO
            {
                AdjustDocument = GetAdjustDocumentModel(adjustDocumentInvoiceModelParams)
            };

            FEAF.solicitudRecepcionFactura request = new FEAF.solicitudRecepcionFactura()
            {
                hashArchivo = hashedDocument,
                archivo = zipFile,
                codigoAmbiente = _settings.EnvironmentType,
                codigoDocumentoSector = _settings.CreditNoteDocumentSectorCode,
                codigoEmision = _settings.Emission,
                codigoModalidad = _settings.BillingModality,
                codigoSistema = _settings.SystemCode,
                codigoSucursal = adjustDocumentParameters.BranchCode,
                codigoPuntoVenta = adjustDocumentParameters.PosCode,
                codigoPuntoVentaSpecified = adjustDocumentParameters.HasPos,
                cufd = adjustDocumentParameters.Cufd,
                cuis = adjustDocumentParameters.Cuis,
                fechaEnvio = emissionDate.ToString("o").Substring(0, 23),
                tipoFacturaDocumento = _settings.CreditNoteType,
                nit = _settings.CompanyNit
            };

            var ebCompraVentaClient = _siatService.GetInstanceFacturaElectronica(_settings.SinToken, _settings.AdjustDocumentServiceURL);
            var ebSyncResponse = await ebCompraVentaClient.recepcionDocumentoAjusteAsync(new FEAF.recepcionDocumentoAjuste(request));

            response.AdjustDocumentSyncResponse = ebSyncResponse.RespuestaServicioFacturacion;

            if (response.AdjustDocumentSyncResponse.transaccion)
            {
                response.AdjustDocument.InvoiceStatusId = InvoiceStatus.Processed;
                response.AdjustDocument.Legend = GetRandomLegend();
                response.AdjustDocument.SinReceptionCode = response.AdjustDocumentSyncResponse.codigoRecepcion;
            }
            else
            {
                response.AdjustDocument.InvoiceStatusId = InvoiceStatus.Rejected;
                response.AdjustDocument.ErrorCode = response.AdjustDocumentSyncResponse.codigoEstado;
                response.AdjustDocument.ErrorDescription = response.AdjustDocumentSyncResponse.codigoDescripcion;
                response.AdjustDocument.Legend = GetRandomLegend();

                var errors = response.AdjustDocumentSyncResponse.mensajesList
                            .Select(e => new ValidationError
                            {
                                Code = e.codigo,
                                Description = e.descripcion
                            }).ToList();
                response.AdjustDocument.ValidationErrors = JsonHelper.Serialize(errors);
            }

            return response;
        }

        public async Task<FEAF.respuestaRecepcion> CanceledAdjustDocument(CanceledAdjustDocumentServiceParamsVM canceledAdjustDocumentParams)
        {

            var ebCompraVentaClient = _siatService.GetInstanceFacturaElectronica(_settings.SinToken, _settings.AdjustDocumentServiceURL);

            var ebSyncResponse = await ebCompraVentaClient.anulacionDocumentoAjusteAsync(new FEAF.anulacionDocumentoAjuste(new FEAF.solicitudAnulacion
            {
                codigoAmbiente = _settings.EnvironmentType,
                codigoSistema = _settings.SystemCode,
                codigoDocumentoSector = _settings.CreditNoteDocumentSectorCode,
                tipoFacturaDocumento = _settings.CreditNoteType,
                codigoEmision = _settings.Emission,
                codigoModalidad = _settings.BillingModality,
                nit = _settings.CompanyNit,
                codigoMotivo = (int)canceledAdjustDocumentParams.ReasonCode,
                codigoPuntoVenta = canceledAdjustDocumentParams.PosCode,
                codigoPuntoVentaSpecified = canceledAdjustDocumentParams.HasPos,
                codigoSucursal = canceledAdjustDocumentParams.BranchCode,
                cuf = canceledAdjustDocumentParams.CufAdjustDocumentToCancel,
                cufd = canceledAdjustDocumentParams.Cufd,
                cuis = canceledAdjustDocumentParams.Cuis
            }));

            return ebSyncResponse.RespuestaServicioFacturacion;
        }

        public async Task<FEAF.respuestaRecepcion> RevertCanceledAdjustDocument(RevertCanceledAdjustDocumentServiceParamsVM revertCanceledAdjustDocumentParams)
        {

            var ebCompraVentaClient = _siatService.GetInstanceFacturaElectronica(_settings.SinToken, _settings.AdjustDocumentServiceURL);

            var ebSyncResponse = await ebCompraVentaClient.reversionAnulacionDocumentoAjusteAsync(new FEAF.reversionAnulacionDocumentoAjuste(new FEAF.solicitudReversionAnulacion
            {
                codigoAmbiente = _settings.EnvironmentType,
                codigoSistema = _settings.SystemCode,
                codigoDocumentoSector = _settings.CreditNoteDocumentSectorCode,
                tipoFacturaDocumento = _settings.CreditNoteType,
                codigoEmision = _settings.Emission,
                codigoModalidad = _settings.BillingModality,
                nit = _settings.CompanyNit,
                codigoPuntoVenta = revertCanceledAdjustDocumentParams.PosCode,
                codigoPuntoVentaSpecified = revertCanceledAdjustDocumentParams.HasPos,
                codigoSucursal = revertCanceledAdjustDocumentParams.BranchCode,
                cuf = revertCanceledAdjustDocumentParams.CufAdjustDocumentToRevertCanceled,
                cufd = revertCanceledAdjustDocumentParams.Cufd,
                cuis = revertCanceledAdjustDocumentParams.Cuis
            }));

            return ebSyncResponse.RespuestaServicioFacturacion;
        }

        private ElectronicInvoice GetAdjustDocumentModel(AdjustDocumentDTO dto)
        {
            var notaCreditoCabecera = dto.NotaCreditoXML.cabecera;
            var electronicInvoice = new ElectronicInvoice
            {
                SurrId = dto.SurrId,
                Cuf = notaCreditoCabecera.cuf,
                CufD = notaCreditoCabecera.cufd,
                CufDControl = dto.CufdControl,
                CustomerId = notaCreditoCabecera.codigoCliente,
                DocumentNumber = notaCreditoCabecera.numeroDocumento,
                DocumentNumberComplement = notaCreditoCabecera.complemento,
                DocumentTypeId = notaCreditoCabecera.codigoTipoDocumentoIdentidad,
                BillingEntity = notaCreditoCabecera.nombreRazonSocial,
                InvoiceNumber = notaCreditoCabecera.numeroNotaCreditoDebito,
                InvoiceDate = dto.InvoiceDate,
                BranchCode = notaCreditoCabecera.codigoSucursal,
                PosCode = notaCreditoCabecera.codigoPuntoVenta,
                Amount = notaCreditoCabecera.montoTotalDevuelto,
                TaxableAmount = notaCreditoCabecera.montoEfectivoCreditoDebito,
                //GiftCardAmount = notaCreditoCabecera.montoGiftCard,
                DiscountAmount = notaCreditoCabecera.montoDescuentoCreditoDebito,
                CurrencyTypeId = (int)CurrencyType.BOLIVIANO,//notaCreditoCabecera.codigoMoneda,
                ExchangeRate = 1,// dto.FacturaXML.cabecera.tipoCambio,
                CurrencyAmount = notaCreditoCabecera.montoTotalDevuelto,//dto.FacturaXML.cabecera.montoTotalMoneda,
                PaymentMethodId = 1,// dto.FacturaXML.cabecera.codigoMetodoPago,
                PaymentTypeId = PaymentType.AdjustDocument,
                //CardNumber = dto.FacturaXML.cabecera.numeroTarjeta,
                Legend = "Ley N° 453: Tienes derecho a recibir información sobre las características y contenidos de los servicios que utilices.",// dto.FacturaXML.cabecera.leyenda,
                PosUser = notaCreditoCabecera.usuario,
                ExceptionCode = notaCreditoCabecera.codigoExcepcion,
                //CafC = notaCreditoCabecera.cafc,
                DocumentSectorCode = notaCreditoCabecera.codigoDocumentoSector,
                SignedDocument = dto.SignedDocument,
                DocumentSignature = dto.DocumentSignature,
                Email = dto.Email,
                Phone = dto.Phone,
                Qr = string.Format(_settings.QrURL, _settings.CompanyNit, notaCreditoCabecera.cuf, notaCreditoCabecera.numeroNotaCreditoDebito, 2),
            };

            electronicInvoice.ElectronicInvoiceDetail = dto.NotaCreditoXML.detalle.Where(n => n.codigoDetalleTransaccion == 2)
                .Select(facturaDetalleXML => new ElectronicInvoiceDetail
                {
                    ProductCode = facturaDetalleXML.codigoProducto,
                    ProductCodeSin = facturaDetalleXML.codigoProductoSin,
                    EconomicActivity = facturaDetalleXML.actividadEconomica,
                    Description = facturaDetalleXML.descripcion,
                    Quantity = facturaDetalleXML.cantidad,
                    MeasurementUnitId = facturaDetalleXML.unidadMedida,
                    Price = facturaDetalleXML.precioUnitario,
                    DiscountAmount = facturaDetalleXML.montoDescuento,
                    SubTotal = facturaDetalleXML.subTotal
                }).ToList();

            return electronicInvoice;
        }
      
        private notaFiscalElectronicaCreditoDebito GetNotaFiscalElectronicaCreditoDebitoModel(ElectronicInvoice invoice, GenerateAdjustDocumentServiceParamsVM adjustDocumentParams, DateTime emissionDate)
        {
            CufParamsVM gcuf = new CufParamsVM
            {
                Nit = _settings.CompanyNit,
                Fecha = emissionDate.ToString("yyyyMMddHHmmssfff"),
                Sucursal = adjustDocumentParams.AdjustDocumentParams.Header.BranchCode,
                Modalidad = _settings.BillingModality,
                Emision = _settings.Emission,
                TipoFactura = _settings.CreditNoteType,
                TipoDocSector = _settings.CreditNoteDocumentSectorCode,
                NumeroFactura = adjustDocumentParams.AdjustDocumentNumber,
                Pos = adjustDocumentParams.AdjustDocumentParams.Header.PosCode
            };

            string cuf = GenerateCuf(gcuf).TrimStart('0') + adjustDocumentParams.CufdControl;


            var detail = new List<notaFiscalElectronicaCreditoDebitoDetalle>();

            detail.AddRange(invoice.ElectronicInvoiceDetail.Select(invoiceDetail => new notaFiscalElectronicaCreditoDebitoDetalle
            {
                actividadEconomica = _settings.EconomicActivity,
                cantidad = invoiceDetail.Quantity,
                codigoDetalleTransaccion = 1,
                codigoProducto = invoiceDetail.ProductCode,
                codigoProductoSin = _settings.ProductCodeSin,
                descripcion = invoiceDetail.Description,
                montoDescuento = invoiceDetail.DiscountAmount,
                precioUnitario = invoiceDetail.Price,
                subTotal = invoiceDetail.SubTotal,
                unidadMedida = (int)invoiceDetail.MeasurementUnitId
            }));

            detail.AddRange(adjustDocumentParams.AdjustDocumentParams.Details.Select(detalle => new notaFiscalElectronicaCreditoDebitoDetalle
            {
                actividadEconomica = _settings.EconomicActivity,
                cantidad = detalle.Quantity,
                codigoDetalleTransaccion = 2,
                codigoProducto = detalle.ProductCode,
                codigoProductoSin = _settings.ProductCodeSin,
                descripcion = detalle.Description,
                montoDescuento = detalle.DiscountAmount,
                precioUnitario = detalle.Price,
                subTotal = detalle.SubTotal,
                unidadMedida = (int)detalle.UnitMeasurement
            }));

            var facturaXML = new notaFiscalElectronicaCreditoDebito
            {
                schemaLocation = "notaElectronicaCreditoDebito.xsd",
                cabecera = new notaFiscalElectronicaCreditoDebitoCabecera
                {
                    codigoCliente = invoice.CustomerId,
                    codigoDocumentoSector = (byte)_settings.CreditNoteDocumentSectorCode,
                    codigoExcepcion = invoice.ExceptionCode,
                    codigoPuntoVenta = adjustDocumentParams.AdjustDocumentParams.Header.PosCode,
                    codigoSucursal = adjustDocumentParams.AdjustDocumentParams.Header.BranchCode,
                    codigoTipoDocumentoIdentidad = invoice.DocumentTypeId,
                    complemento = invoice.DocumentNumberComplement,
                    cuf = cuf,
                    cufd = adjustDocumentParams.Cufd,
                    direccion = _settings.CompanyAddress,
                    fechaEmision = new DateTime(emissionDate.Ticks).ToString("o"),
                    fechaEmisionFactura = new DateTime(invoice.InvoiceDate.Ticks).ToString("o"),
                    leyenda = GetRandomLegend(),
                    montoDescuentoCreditoDebito = adjustDocumentParams.AdjustDocumentParams.Header.DiscountAmount,
                    montoEfectivoCreditoDebito = Math.Round(adjustDocumentParams.AdjustDocumentParams.Header.ReturnAmount * 0.13m, 2),
                    montoTotalDevuelto = adjustDocumentParams.AdjustDocumentParams.Header.ReturnAmount,
                    montoTotalOriginal = invoice.Amount + (invoice.DiscountAmount ?? 0),
                    municipio = _settings.CompanyCity,
                    nitEmisor = _settings.CompanyNit,
                    nombreRazonSocial = invoice.BillingEntity,
                    numeroAutorizacionCuf = invoice.Cuf,
                    numeroDocumento = invoice.DocumentNumber,
                    numeroFactura = invoice.InvoiceNumber,
                    numeroNotaCreditoDebito = adjustDocumentParams.AdjustDocumentNumber,
                    razonSocialEmisor = _settings.CompanyName,
                    telefono = _settings.CompanyPhone,
                    usuario = adjustDocumentParams.AdjustDocumentParams.Header.UserCode
                },
                detalle = detail.ToArray(),
            };

            return facturaXML;
        }
      
        private XmlDocument SerializarXMLNotaFiscal(notaFiscalElectronicaCreditoDebito adjustDocument)
        {
            XmlDocument doc = new XmlDocument();
            doc.PreserveWhitespace = true;
            using (MemoryStream stream = new MemoryStream())
            using (StreamWriter streamWriter = new StreamWriter(stream, System.Text.Encoding.UTF8))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(notaFiscalElectronicaCreditoDebito));
                serializer.Serialize(streamWriter, adjustDocument);
                stream.Position = 0;
                doc.Load(stream);
            }
            return doc;
        }

    }
}