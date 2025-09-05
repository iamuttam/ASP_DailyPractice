using AutoMapper;
using iNube.Utility.Framework.Notification;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using iNube.Utility.Framework.LogPrivider.LogService;
using iNube.Services.Provider.IntegrationServices;
using iNube.Services.Provider.Helpers;
using iNube.Utility.Framework.Model;
using System;
using System.Text;
using System.Collections.Generic;
using iNube.Services.Provider.Models;
using System.Linq;
using Provider.Helpers;
using iNube.Services.Provider.Entities.ClaimInwardSpecific;
using iNube.Services.Provider.Entities;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace iNube.Services.Provider
{
    public interface IProviderService
    {
        Task<HospitalSearchResponse> GetHospitalDetails(DTOHospitalSearch search, ApiContext context);
        Task<HospSearchResultModel> HospitalSearchById(decimal? HospitalId, ApiContext context);
        Task<SearchModelDTO> ProviderSearch(SearchModel model, ApiContext context);
        Task<GetClaimDto> GetProviderName(string ProviderName, ApiContext context);

        Task<Provider1> _LoadProviderDashBoards(string TypeVAPT, string StatusIdVAPT, string UserVAPT, ApiContext context);
        Task<Provider1> ProviderEmpanelment(string SectionIDVAPT, string providerIdVAPT, string ReqTypeVAPT, string StatusIdVAPT, string TypeVAPT, string ProviderRefNoVAPT, string UserVAPT, string WorkItemNoVAPT, string SearchTypeVAPT, string GuestRoleVAPT, string EditTypeForProviderVAPT, ApiContext context);
       Task<Provider1> EmpanelmentSections(string SectionIDVAPT, string _providerIDVAPT, string _providerTypeVAPT, string StatusIDVAPT, string TypeVAPT, string ProviderRefNoVAPT, string EmpanelmentSectionIDVAPT, string WorkItemNoVAPT, string FirstTimeVAPT, string UniqueProviderIDVAPT, string SearchTypeVAPT, string GuestUserRoleVAPT, string EditTypeForProviderVAPT, string CreatedRoleVAPT, ApiContext context);
        Task<Provider1> GetAllFlowsAuditLogOfProvider(string provideridVAPT, ApiContext context);
       Task<ProviderDeEmpanelmentL> ProviderDeEmpanelment(string ProviderIdVAPT, string WorkFlowIdVAPT, string StatusIdVAPT, string UserVAPT, string TypeVAPT, string DeoActionVAPT, ApiContext context);
        Task<VoluntaryTerminationL> VoluntaryTermination(string StatusIdVAPT, string TerminationIDVAPT, string UserVAPT, string ProviderIdVAPT, string WorkItemNoVAPT, string TerminationLetterVAPT, string portalletterVAPT, ApiContext context);
        Task<ClaimTaskGridL> ClaimTaskGrid(string value, string claimType, ApiContext context);
        Task<GetTPAProviderSecBL> GetTPAForProviderSectionB(ApiContext context);
        Task<GetTPAProviderSecBL> GetMstGovernmentschemes(ApiContext context);
        Task<InsertSectionBL> InsertSectionB(Providers objProviders, string DeEmpaneledFile, string Deempanelledfilename, ApiContext context);
        Task<InsertSectionBL> ITEnablement(Providers objProviders, ApiContext context);
        Task<InsertSectionBL> InsertSectionD(Providers ObjProviders, ApiContext context);
        Task<InsertSectionBL> InsertSectionE(Providers objProvider, ApiContext context);
        Task<TDSVersionL> LoadTDSDetails(string TDSVersionID, string ActionType, ApiContext context);
        Task<Provider1> GuestRoleEmpanelmentApplication(string StatusIDVAPT, string GuestRoleVAPT, ApiContext context);
        Task<Provider1> GetRecordsByStatusforPortalRenewal(int StatusId, string User, string Type, ApiContext context);
        Task<GetEmpanelmentDocketL> GetEmpanelmentDocket(string StatusIdVAPT, string UserVAPT, string ReferenceNoVAPT, string TypeVAPT, string WorkItemNoVAPT, ApiContext context);
        //// Task<GetEmpanelmentDocketsL> EmpanelD(ProviderDocketDetails ProviderDocketDetails, string UploadedFiles, string DeoAction, WorkFlowTemp workFlowTemp, string NextStateName, string completedtime, string dispatchtime, string receivedtime, string CompletedDateTime, ApiContext context);
        Task<SaveEmpanelmentDetailsL> SaveEmpanelmentDetails(Providers objProviders, string Files, string AccreditationFiles, ApiContext context);
         Task<sectionFEmpanelmentL> sectionFEmpanelment(Providers objProvider, string Pancardfile, string Pancardfilename, string fileIndex, string FileName, ApiContext context);
        Task<sectionFEmpanelmentL> SectionGEmpanelment(Providers objProvider, ApiContext context);
        Task<InsertSectionH> InsertSectionH(ProviderSectionH ProviderSectionH, ApiContext context);
        Task<sectionFEmpanelmentL> SectionIEmpanelment(Providers objProvider, ApiContext context);
        Task<sectionFEmpanelmentL> SectionJEmpanelment(Providers objProvider, ApiContext context);
        Task<sectionFEmpanelmentL> ReferenceID(Providers providers, ApiContext context);
        Task<SectionWiseInspectionL> SectionWiseInspection(string CurrentSectionName, int? ProviderID, string NavigateSectionName, string ProviderRefNo, ApiContext context);
        Task<InspectionDetailsByAllSectionsL> InspectionDetailsByAllSections(Providers objProviders, string DMSReferenceNumber, string FileIndex, string FileName, ApiContext context);
        Task<ApplicationScrutinyL> ApplicationScrutiny(Providers objProviders, string StateName, string Remarks, ApiContext context);
        Task<PendingPhysicalVerificationL> PendingPhysicalVerification(Providers objProviders, string StateName, string Remarks, string PhysicalVerified, string Guestuserremarks, string Guestuserstatustext, ApiContext context);
        Task<Provider1> LoadProviderDashBoardsForPortalRenewal(string TypeVAPT, string StatusIdVAPT, string UserVAPT, ApiContext context);
        /// Task<DEOUserGridData> GridModel(string ID, ApiContext context);
        Task<UploadHomeReportL> UploadHomeReport(string Name, ApiContext context);
        Task<CheckProviderNameExistsL> CheckProviderExist(string ProviderName, ApiContext context);
        Task<CheckProviderNameExistsL> CreateRoleAndUserForEmpanelledProvider(string HospitalID, ApiContext context);
        Task<CheckProviderNameExistsL> IsRegistrationNoUnique(string RegistrationNo, ApiContext context);
        Task<CheckProviderNameExistsL> IsAdminstrativeHead_NameUnique(string AdminstrativeHead_Name, ApiContext context);
        Task<CheckProviderNameExistsL> IsAdminstrativeHead_EmailIdUnique(string AdminstrativeHead_EmailId, ApiContext context);
        Task<CheckProviderNameExistsL> IsAdminstrativeHead_ContactNoUnique(string AdminstrativeHead_ContactNo, ApiContext context);
        Task<CheckProviderNameExistsL> IsAdministrativeHead_FaxNoUnique(string AdministrativeHead_FaxNo, ApiContext context);
        Task<CheckProviderNameExistsL> IsPanNoUnique(string PANno, string ProviderID, ApiContext context);
        Task<CheckProviderNameExistsL> IsIFSCCodeUnique(string IFSCCode, string ProviderID, ApiContext context);
        Task<CheckProviderNameExistsL> IsAccountNoUnique(string AccountNo, string ProviderID, string BankName, ApiContext context);
        Task<CheckProviderNameExistsL> DecisiononWatchlistPendingForProvider(int? ProviderID, string HospitalID, ApiContext context);
        Task<CheckProviderNameExistsL> UploadWatchListBulk(string FileName, string Filepath, ApiContext context);
        Task<CheckProviderNameExistsL> GenerateDispatchLetter(Providers objdispatchdetails, ApiContext context);
        Task<DuplicateExistByStateL> DuplicateExistByState(string ProviderName, int? StateID, int? DistrictID, int? AreaID, int? PincodeID, string ProviderID, string Address, ApiContext context);
        Task<IsProviderGroupExistL> IsProviderGroupExist(string GroupName, decimal GroupID, ApiContext context);
        Task<IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeIDL> IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeID(string ProviderName, int? StateID, int? DistrictID, int? AreaID, int? PincodeID, string ProviderID, string Address, ApiContext context);
        Task<IsIIBCodeExistL> IIBCodeExist(string IIBCode, int? ProviderID, ApiContext context);
        Task<IsProviderPartyCodeExistL> ProviderPartyCodeExist(string PartyCode, int? ProviderID, ApiContext context);
        Task<SearchModelL> SearchGrid(SearchModel SearchModel, ApiContext context);
        Task<validateRenewalConstraintsL> validateRenewalConstraints(int ProviderId, ApiContext context);
        Task<GetProviderNameL> GetProvidersName(string ProviderName, ApiContext context);
        Task<GetDistrictsByStateL> GetDistrictsByState(int StateId, ApiContext context);
        Task<GetCitiesByDistrictL> GetCitiesByDistrict(int DistrictID, ApiContext context);
        //Task<GenerateExcelForSearchProvider> GenerateExcel(SearchModel SearchModel, ApiContext context);
        Task<GetProviderNameSmartSearchL> GetProviderNameSmartSearch(string ProviderName, ApiContext context);
        Task<Provider1> NonNetworkHospitalss(string WorkItemNo, string ProviderName, string HospitalIDs, ApiContext context);
        Task<GetPhysicalVerificationReportL> PhysicalVerificationReport(Providers objProviders, string DMSReferenceNumber, string FileIndex, string StateName, string Remarks, string InspectionDateTime, ApiContext context);
        Task<GetGenerateMOUL> GenerateMOU(Providers objProviders, string MouEffDetails, string StateName, string Remarks, ApiContext context);
        Task<GetMailSendToProviderForMOUL> MailSendToProviderForMOU(string ProviderID, string MailStatusID, string Fromdate, string Todate, ApiContext context);
        Task<GetPendingMOUL> PendingMOU(Providers objProviders, string StateName, string Remarks, string CommitteeFilepath, string CommitteeFileName, ApiContext context);
        Task<ProviderWelcomeKit1> _LoadWelcomeKitGrid(int providerID, ApiContext context);
        Task<ProviderWelcomeKit1> LoadWelcomeGridNextPage(string providerId, int? Page, ApiContext context);
        Task<NonNetworkHospitalRegistrationL> NonNetworkHospitalRegistration(ApiContext context);
        Task<Provider1> SaveNonnetworkHospital(Providers objproviders, ApiContext context);
        Task<Provider1> ShowProviderDetailsWithOutIIBCode(ApiContext context);
        Task<BulkSOC1> BulkSOCGrid(string TypeName, string MasterType, int OrgID, decimal SOC_VersionID, string FileType, ApiContext context);
        Task<Provider1> LoadHospitalDetailsForIIBID(decimal? ProviderID, ApiContext context);
        Task<Provider1> ModifyProviderSearchGrid(Providers Objproviders, ApiContext context);
        
        Task<WCkitGeneration1> WelcomekitGeneration(int providerid, ApiContext context);
        Task<GradeByCategoryandscore1> GetGradeByCategoryandscore(int? TypeID, int? CategoryID, string Score, int ProviderID, ApiContext context);
        Task<Provider1> AutoCompleteProviderDetails(string ProviderName, string ProviderId, ApiContext context);
        Task<Provider1> GetDraftRecords(string Status, string User, string Type, ApiContext context);
        Task<RoleModelDTO> ConfigureRoleForDisputeCommunication(OrganisationModel objOrganisationModel, string HospitalID, ApiContext context);
        Task<GetOfficeIdL> GetOfficeIdByOrganizationId(decimal orgid, ApiContext context);
        Task<Provider1> NonNetworkHospitals(string WorkItemNo, ApiContext context);
        Task<Provider1> _NonNetworkHospitalsPage(int? Page, string ProviderName, string HospitalIDs, ApiContext context);
        //Task<Provider1> NonNetworkHospitalRegistration(string WorkItemNo, ApiContext context);
        Task<Provider1> UpdateNonNetworkHospital(Providers objProviders, ApiContext context);
      
       
        Task<Provider1> GridForBankDetails(string AccountNo, string BankName, ApiContext context);
        
        Task<Provider1> _LoadSearchedProviders(int? Page, string StateID, string DistrictID, string CityID, string ProviderName, ApiContext context);
        Task<Provider1> GetProviderDetails(string ProviderID, ApiContext context);
        Task<Provider1> LoadVoluntaryTerminationDEO_NextPage(int? Page, string StatusId, string User, string Id, string Type, string WorkItemNo, ApiContext context);
        Task<ProviderTerminationListL> _LoadVoluntaryTerminationGridNextPage(int? Page, string StatusId, string User, string TerminationLetter, ApiContext context);
        Task<Provider1> SaveVoluntaryTermination(Providers providerDetails, string stateName, string EffectiveDate, ApiContext context);
        Task<ProviderTerminationListL> ProviderVoluntaryTerminationGrid(string StatusIdVAPT, ApiContext context);
        Task<ProviderTerminationListL> ProviderVoluntaryTerminationGridNextPage(int? Page, string StatusID, ApiContext context);
        
        Task<GetClaimDto> _LoadConfiguredProviderTypes(ApiContext context);
        Task<GetClaimDto> _LoadConfiguredProviderCategories(string ProviderTypeId, ApiContext context);
        Task<Provider1> GuestRoleEmpanelmentApplicationNxtPage(string StatusID, string GuestRole, int? Page, ApiContext context);
        Task<Provider1> LoadProviderGridNextPage(int? Page, string StatusId, string Type, string User, ApiContext context);
        Task<InwardDetailsL> _LoadEmpanelmentInwardGrid(string InwardType, string WorkflowStatus, string Type, string UserType, ApiContext context);
        Task<InwardDetailsL> LoadEmpanelmentInwardGridNextPage(int? Page, string InwardType, string WorkflowStatus, string Type, string UserType, ApiContext context);
        Task<Provider1> _LoadInvestigationGrid(string TypeVAPT, string StatusIdVAPT, ApiContext context);
        Task<Provider1> _LoadInvestigationGridNextPage(int? Page, string Type, string StatusId, ApiContext context);
        Task<Provider1> Welcomekitletter(int providerid, string printtype, ApiContext context);
        Task<Provider1> MOUdispatchedletter(int providerid, string inscmpny, string Statusid, string Fromdate, string Todate, ApiContext context);
        Task<Provider1> GenerateRegretLetter(int providerid, string printtype, ApiContext context);
        Task<Provider1> Deempanelmentletter(int providerid, string suspensionid, string printtype, ApiContext context);
        Task<Provider1> ShowcauseNotice(int providerid, string suspensionid, string Remarks, string printtype, ApiContext context);
        Task<Provider1> suspensionrevocation(int providerid, string suspensionid, string printtype, ApiContext context);
        Task<Provider1> temporarysuspension(int providerid, string suspensionid, string printtype, ApiContext context);
        Task<Provider1> suspensionrevocationwithwarning(int providerid, string suspensionid, string printtype, ApiContext context);
        Task<Provider1> TerminationLetter(int providerid, string TerminationID, string printype, ApiContext context);
        Task<SearchModelL> SearchGridNextpage(int? Page, string EntireData, ApiContext context);
        Task<WorkFlowTempL> WorkflowDropdown(string Id, string con1, string ProType, ApiContext context);
        Task<ProviderWorkFlowActivityLogL> DEOInwardWorkItem(string WorkItemNo, string WorkItemNoStatus, string UserType, ApiContext context);
        Task<Provider1> DisplayReferenceID(string ProviderReferenceNo, string HospitalID, string StatusID, ApiContext context);
        Task<ProviderWorkFlowActivityLogL> WorkItemSendToCoOrdinator(ProviderWorkFlowActivityLog objProviderWorkFlowActivityLog, ApiContext context);
        Task<ProviderWorkFlowActivityLogL> GetAllInwardRemarks(string InwardWorkItemNo, ApiContext context);
        Task<GetClaimDto> GetLetterTypes(ApiContext context);
        Task<Provider1> ProviderBulkprintdata(string lettertype, string inscmpname, string fromdate, string todate, ApiContext context);
        Task<Provider1> Providerbulkgridalldata(string LetterType, string inscmpname, string fromdate, string todate, ApiContext context);
        Task<ProviderCategorizationL> ProviderCategorization(ApiContext context);
        Task<ProviderCategorizationL> ProviderCategorizationConfigure(int providertypeid, ApiContext context);
        Task<ProviderCategorizationL> ProviderCategorizationView(int providertypeid, ApiContext context);
        Task<ProviderCategorizationL> SaveCategoryforrespectiveProviderType(int providertypeid, ProviderCategorization objProviderCategorization, ApiContext context);
        Task<ProviderCategorizationL> saveProviderCategorization(ProviderCategorization objProviderCategorization, ApiContext context);
        Task<ProviderGroupsL> LoadProviderGroupGrid(ApiContext context);
        Task<ProviderGroupsL> LoadProviderGroupGridNextPage(int? Page, ApiContext context);
        Task<ProviderGroupsL> GetAllDataForProviderGroup(ApiContext context);
        //Task<ProviderGroupsL> SaveProvidergroup(ProviderGroups objProviderGroup, ApiContext context);
        //Task<ProviderGradingParameterL> _SaveGradingDetails(IEnumerable<GradingParameterStructure> postedValues, ApiContext context);

    }

    public class ProviderService : IProviderService
    {
        // private MICABFNContext _context = null;

        private RSDB_LIVE_Jun26Context _context;

        private IMapper _mapper;
        private readonly AppSettings _appSettings;
        private readonly IEmailService _emailService;
        private IIntegrationService _integrationService;
        private IConfiguration _configuration;
        private ILoggerManager _logger;
        public DbHelper dbHelper;

        public ProviderService(RSDB_LIVE_Jun26Context context, IConfiguration configuration, IIntegrationService integrationService, ILoggerManager logger, IMapper mapper, IOptions<AppSettings> appSettings, IEmailService emailService)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _appSettings = appSettings.Value;
            _emailService = emailService;
            _integrationService = integrationService;
            _configuration = configuration;
            dbHelper = new DbHelper(new IntegrationService(configuration, new LoggerManager(configuration)));
        }

        public async Task<HospitalSearchResponse> GetHospitalDetails(DTOHospitalSearch search, ApiContext apiContext)
        {
            _context = (RSDB_LIVE_Jun26Context)(await DbManager.GetContextAsync(apiContext.ProductType, apiContext.ServerType, _configuration));

            //string wrkItmType = "";
            //if (!string.IsNullOrEmpty(search.WorkitemNo))
            //wrkItmType = search.WorkitemNo.Substring(0, 3);
            //StringBuilder build = new StringBuilder();
            //if (String.IsNullOrEmpty(search.UHID) && String.IsNullOrEmpty(search.Pincode) && String.IsNullOrEmpty(search.HospitalDistrict) && String.IsNullOrEmpty(search.HospitalState) && String.IsNullOrEmpty(search.HospitalCity) && String.IsNullOrEmpty(search.HospitalID) && String.IsNullOrEmpty(search.HospitalName))
            //    build.Append(search.WorkitemNo);
            //if (String.IsNullOrEmpty(search.WorkitemNo) && String.IsNullOrEmpty(search.Pincode) && String.IsNullOrEmpty(search.HospitalDistrict) && String.IsNullOrEmpty(search.HospitalState) && String.IsNullOrEmpty(search.HospitalCity) && String.IsNullOrEmpty(search.HospitalID) && String.IsNullOrEmpty(search.HospitalName))
            //    build.Append(search.UHID);
            ////  else
            ////    build.Append("," + search.CorporateName);
            //if (String.IsNullOrEmpty(search.WorkitemNo) && String.IsNullOrEmpty(search.UHID) && String.IsNullOrEmpty(search.HospitalDistrict) && String.IsNullOrEmpty(search.HospitalState) && String.IsNullOrEmpty(search.HospitalCity) && String.IsNullOrEmpty(search.HospitalID) && String.IsNullOrEmpty(search.HospitalName))
            //    build.Append(search.Pincode);
            ////else                                                                                                                            
            ////  build.Append("," + search.MemberName);
            //if (String.IsNullOrEmpty(search.WorkitemNo)  && String.IsNullOrEmpty(search.UHID) && String.IsNullOrEmpty( search.Pincode)&&  String.IsNullOrEmpty(search.HospitalState) && String.IsNullOrEmpty(search.HospitalCity) && String.IsNullOrEmpty(search.HospitalID)&& String.IsNullOrEmpty(search.HospitalName ))
            //    build.Append(search.HospitalDistrict);
            ////else
            ////  build.Append("," + search.EmployeeId);
            //if (String.IsNullOrEmpty(search.WorkitemNo) && String.IsNullOrEmpty(search.UHID) && String.IsNullOrEmpty(search.Pincode) && String.IsNullOrEmpty(search.HospitalDistrict) && String.IsNullOrEmpty(search.HospitalState) &&  String.IsNullOrEmpty(search.HospitalID) && String.IsNullOrEmpty(search.HospitalName))
            //    build.Append(search.HospitalCity);
            ////else
            ////  build.Append("," + search.PolicyNumber);
            //if (String.IsNullOrEmpty(search.WorkitemNo) && String.IsNullOrEmpty(search.UHID) && String.IsNullOrEmpty(search.Pincode) && String.IsNullOrEmpty(search.HospitalDistrict) && String.IsNullOrEmpty(search.HospitalState) && String.IsNullOrEmpty(search.HospitalCity) &&  String.IsNullOrEmpty(search.HospitalName))
            //    build.Append(search.HospitalID);
            ////else
            ////  build.Append("," + search.UHID);
            //if (String.IsNullOrEmpty(search.WorkitemNo) && String.IsNullOrEmpty(search.UHID) && String.IsNullOrEmpty(search.Pincode) && String.IsNullOrEmpty(search.HospitalDistrict) && String.IsNullOrEmpty(search.HospitalState) && String.IsNullOrEmpty(search.HospitalCity) && String.IsNullOrEmpty(search.HospitalID) )
            //    build.Append(search.HospitalName);


            string wrkItmType = "";
            if (!string.IsNullOrEmpty(search.WorkitemNo))
                wrkItmType = search.WorkitemNo.Substring(0, 3);
            StringBuilder build = new StringBuilder();
            // SearchContent = SearchContent[0].Split(':');
            if (!string.IsNullOrEmpty(search.HospitalName))
                build.Append(search.HospitalName.Replace('_', ' '));
            build.Append("," + null);
            if (!string.IsNullOrEmpty(search.HospitalState))
            {
                build.Append("," + search.HospitalState.Replace('_', ' '));
            }
            else
            {
                build.Append("," + null);
            }
            if (!string.IsNullOrEmpty(search.HospitalDistrict))
            {
                build.Append("," + search.HospitalDistrict.Replace('_', ' '));
            }
            else
            {
                build.Append("," + null);
            }
            if (!string.IsNullOrEmpty(search.HospitalCity))
            {
                build.Append("," + search.HospitalCity.Replace('_', ' '));
            }
            else
            {
                build.Append("," + null);
            }
            if (!string.IsNullOrEmpty(search.Pincode))
            {
                build.Append("," + search.Pincode.Replace('_', ' '));
            }
            else
            {
                build.Append("," + null);
            }
            build.Append("," + search.UHID);
            //build.Append("," + SearchContent[6].Replace('_', ' ')); //Added for HospitalID
            string HospID = null;
            if (!string.IsNullOrEmpty(search.HospitalID))
            {
                HospID = search.HospitalID;
            }

            HospitalSearchResponse response = new HospitalSearchResponse();
            List<usp_CommonSearch_Result> model = new List<usp_CommonSearch_Result>();


            model = GetHospitalDetails(ModuleConstants.RemClaimsHospital, build.ToString());

            //  if (HospID != null)
            if (!(string.IsNullOrEmpty(HospID)))
            {
                model = model.Where(x => x.HospitalID == HospID).Select(x => x).ToList();
            }
            foreach (var item in model)
            {
                var providerid = Convert.ToDecimal(item.ProviderID);
                var providerdata = _context.TblProvider.Where(x => x.ProviderId == providerid).FirstOrDefault();
                if (providerdata != null)
                {
                    var area = _context.TblMstArea.Select(a => a);
                    HospSearchResultModel data = new HospSearchResultModel();
                    data.HospName = item.HospitalName;
                    data.State = item.StateName;
                    data.District = item.DistrictName;
                    data.City = item.CityName;
                    data.ProviderID = item.ProviderID;
                    data.Address = item.Address;
                    data.PinCode = item.PinCode;
                    data.ContactNo = item.ContactNo;
                    data.HospitalID = item.HospitalID;
                    data.StateID = providerdata.StateId;
                    data.DistrictID = providerdata.DistrictId;
                    data.CityID = providerdata.CityId;
                    data.AreaID = area.FirstOrDefault(a => a.CityId == data.CityID).AreaId;
                    response.Status = BusinessStatus.Ok;

                    response.HospitalDetails.Add(data);
                }
            }
            return response;
        }
        private List<usp_CommonSearch_Result> GetHospitalDetails(string SearchType, string SearchContent)
        {
            var connectionString = _configuration.GetConnectionString("RSDBConnection");
            List<usp_CommonSearch_Result> lst = new List<usp_CommonSearch_Result>();

            string connString = _configuration.GetConnectionString("RSDBConnection");
            string sql = "usp_CommonSearch";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlDataAdapter da = new SqlDataAdapter())
                {
                    da.SelectCommand = new SqlCommand(sql, conn);
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("@SearchType", SearchType);
                    da.SelectCommand.Parameters.AddWithValue("@SearchContent", SearchContent);
                    da.SelectCommand.CommandTimeout = 5000;
                    DataSet ds = new DataSet();
                    da.Fill(ds, "usp_CommonSearch");
                    DataTable dt = ds.Tables["result_name"];
                    for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                    {
                        usp_CommonSearch_Result l = new usp_CommonSearch_Result();

                        l.HospitalName = ds.Tables[0].Rows[i]["HospitalName"].ToString();
                        l.StateName = ds.Tables[0].Rows[i]["StateName"].ToString();
                        l.DistrictName = ds.Tables[0].Rows[i]["DistrictName"].ToString();
                        l.CityName = ds.Tables[0].Rows[i]["CityName"].ToString();
                        l.ProviderID = ds.Tables[0].Rows[i]["ProviderID"].ToString();
                        l.Address = ds.Tables[0].Rows[i]["Address"].ToString();
                        l.PinCode = ds.Tables[0].Rows[i]["PinCode"].ToString();
                        l.ContactNo = ds.Tables[0].Rows[i]["ContactNo"].ToString();
                        l.HospitalID = ds.Tables[0].Rows[i]["HospitalID"].ToString();

                        lst.Add(l);
                    }

                }

            }
            return lst;

        }
        public async Task<HospSearchResultModel> HospitalSearchById(decimal? HospitalId, ApiContext apiContext)
        {
            _context = (RSDB_LIVE_Jun26Context)(await DbManager.GetContextAsync(apiContext.ProductType, apiContext.ServerType, _configuration));
            var district = _context.TblMstDistrict.Select(a => a);
            var state = _context.TblMstState.Select(a => a);
            var city = _context.TblMstCity.Select(a => a);

            var providerdata = _context.TblProvider.Where(x => x.ProviderId == HospitalId).FirstOrDefault();
            //HospitalSearchResponse response = new HospitalSearchResponse();
            HospSearchResultModel data = new HospSearchResultModel();

            data.HospName = providerdata.ProviderName;
            data.State = state.FirstOrDefault(a => a.StateId == providerdata.StateId).StateName;
            data.District = district.FirstOrDefault(a => a.DistrictId == providerdata.DistrictId).DistrictName;
            data.City = city.FirstOrDefault(a => a.CityId == providerdata.CityId).CityName;
            data.Address = providerdata.Address;
            data.HospitalID = providerdata.HospitalId;
            data.CityID = providerdata.CityId;
            data.StateID = providerdata.StateId;
            data.DistrictID = providerdata.DistrictId;

            //response.HospitalDetails.Add(data);
            //response.Status = BusinessStatus.Ok;
            return data;

        }
        public async Task<SearchModelDTO> ProviderSearch(SearchModel searchModel, ApiContext apiContext)
        {
            _context = (RSDB_LIVE_Jun26Context)(await DbManager.GetContextAsync(apiContext.ProductType, apiContext.ServerType, _configuration));
            SearchModelDTO response = new SearchModelDTO();
            SearchModel result = new SearchModel();
            result.HospitalID = "062018004561";
            result.ApplicationID = "0101081806277501";
            result.ProviderName = "Vasan Eye Care";
            result.Address = "#310, TTK Road, Alwarpet";
            result.ProviderStatus = "Provider Empanelled";
            result.RohiniCode = "8900080203082";
            result.CurrentProcess = "Empanelment Process Completed";
            result.HospitalType = "Network";
            response.searchModel.Add(result);
            response.Status = BusinessStatus.Ok;
            return response;

        }
        public async Task<GetClaimDto> GetProviderName(string Type, ApiContext apiContext)
        {
            _context = (RSDB_LIVE_Jun26Context)(await DbManager.GetContextAsync(apiContext.ProductType, apiContext.ServerType, _configuration));
            GetClaimDto response = new GetClaimDto();
            List<MasDTO> data;
            response.mType = "ProviderName";
            data = _context.TblProvider.Select(a => new MasDTO
            {
                mID = a.ProviderId,
                mType = "ProviderName",
                mValue = a.ProviderName
            }).ToList();
            response.mdata = data;
            response.Status = BusinessStatus.Ok;
            return response;


        }
        public async Task<ProviderDTO> GetNonNetworkHospital(string HospitalID, ApiContext apiContext)
        {
            _context = (RSDB_LIVE_Jun26Context)(await DbManager.GetContextAsync(apiContext.ProductType, apiContext.ServerType, _configuration));
            ProviderDTO ObjProviders = new ProviderDTO();
            TblProvider objtblProvider = _context.TblProvider.Where(x => x.HospitalId == HospitalID).FirstOrDefault();
            //    IEnumerable<MasterListItem> Lstcountry = objMasterController.GetCountryDetails();
            //ObjProviders.LstAllCountries = Lstcountry;
            //    ObjProviders.nonNetworkHospitalDetails = new NonNetworkHospitalDetails();
            //    ObjProviders.nonNetworkHospitalDetails.Country = objtblProvider.CountryID;
            //    ObjProviders.nonNetworkHospitalDetails.StateID = objtblProvider.StateID;
            //    ObjProviders.ProviderID = Convert.ToInt32(objtblProvider.ProviderID);
            //    ObjProviders.nonNetworkHospitalDetails.ProviderName = objtblProvider.ProviderName;
            //    ObjProviders.nonNetworkHospitalDetails.Address = objtblProvider.Address;
            //    ObjProviders.nonNetworkHospitalDetails.DistrictID = objtblProvider.DistrictID;
            //    ObjProviders.nonNetworkHospitalDetails.CityID = objtblProvider.CityID;
            //    ObjProviders.nonNetworkHospitalDetails.PinCodeID = objtblProvider.PinCodeID;
            //    ObjProviders.nonNetworkHospitalDetails.IIBID = objtblProvider.IIBID;
            //    ObjProviders.ProviderCategoryID = objtblProvider.ProviderCategoryID;
            //    ObjProviders.ProviderTypeID = objtblProvider.ProviderTypeID;
            //    ObjProviders.ProviderSubCategoryID = objtblProvider.ProviderSubCategoryID;
            //    ObjProviders.IsIndia = objtblProvider.IsIndia;

            //    foreach (var item in objtblProvider.tblProviderDetails)
            //    {
            //        ObjProviders.nonNetworkHospitalDetails.OwnerShip_Nature = item.OwnerShip_Nature;
            //        ObjProviders.nonNetworkHospitalDetails.AdminstrativeHead_ContactNo = item.AdminstrativeHead_ContactNo;
            //        ObjProviders.nonNetworkHospitalDetails.AdministrativeHead_FaxNo = item.AdministrativeHead_FaxNo;
            //        ObjProviders.nonNetworkHospitalDetails.AdminstrativeHead_EmailId = item.AdminstrativeHead_EmailId;
            //        ObjProviders.IsRMO = item.IsRMO;
            //        ObjProviders.IsQualifiedNurse = item.IsQualifiedNurse;
            //        ObjProviders.IsRecordsMaintained = item.IsRecordsMaintained;

            //    }
            //    if (objtblProvider.tblProviderRegDetails != null && objtblProvider.tblProviderRegDetails.Count() > 0)
            //    {
            //        ObjProviders.nonNetworkHospitalDetails.RegistrationNumber = objtblProvider.tblProviderRegDetails.FirstOrDefault().RegistrationNo;
            //        ObjProviders.nonNetworkHospitalDetails.RegisteringBody = objtblProvider.tblProviderRegDetails.FirstOrDefault().HospitalRegisteredAuthority;
            //    }

            //    string OwnershipType = CrossCutting_Constants.OwnershipType;
            //    IEnumerable<MasterListItem> LstMasterOwnershipType = objMasterController.GetCommonTypes(OwnershipType);
            //    ObjProviders.MstCommonType = LstMasterOwnershipType;

            //    IEnumerable<MasterListItem> LstState = objMasterController.GetStateByCountry(Convert.ToInt32(ObjProviders.nonNetworkHospitalDetails.Country));
            //    ObjProviders.LstAllDistricts = objMasterController.GetDistrictsByState(Convert.ToInt32(ObjProviders.nonNetworkHospitalDetails.StateID));
            //    ObjProviders.LstAllCities = objMasterController.GetCitiesByDistrict(Convert.ToInt32(ObjProviders.nonNetworkHospitalDetails.DistrictID));
            //    ObjProviders.LstAllAreas = objMasterController.GetAreasPinCodeByCity(Convert.ToInt32(ObjProviders.nonNetworkHospitalDetails.CityID));
            //    ObjProviders.LstAllStates = LstState;

            //    ObjProviders.LstProviderType = objMasterController.GetCommonTypes("ProviderTypes").OrderBy(x => x.Value);

            //    IEnumerable<MasterListItem> LstProviderCategory = objMasterController.GetProviderCategoryForSOC(Convert.ToInt32(ObjProviders.ProviderTypeID));
            //    ObjProviders.LstProviderCategory = LstProviderCategory.OrderBy(x => x.Value);

            //    IEnumerable<MasterListItem> LstProviderSubCategory = objMasterController.GetProviderSubCategoryForSOC(Convert.ToInt32(ObjProviders.ProviderCategoryID));
            //    ObjProviders.LstProviderSubCategory = LstProviderSubCategory.OrderBy(x => x.Value);


            //    ObjProviders.ContactDetails = new List<ContactDetails>();
            //    // List<string> lstemail = new List<string>();
            //    //lstemail = ObjProviders.nonNetworkHospitalDetails.AdminstrativeHead_EmailId.Split(',').ToList();

            //    List<string> lstemail = !string.IsNullOrEmpty(ObjProviders.nonNetworkHospitalDetails.AdminstrativeHead_EmailId) ? ObjProviders.nonNetworkHospitalDetails.AdminstrativeHead_EmailId.Split(',').ToList() : new List<string>();

            //    List<string> lstcontact = new List<string>();

            //    lstcontact = !string.IsNullOrEmpty(ObjProviders.nonNetworkHospitalDetails.AdminstrativeHead_ContactNo) ? ObjProviders.nonNetworkHospitalDetails.AdminstrativeHead_ContactNo.Split(',').ToList() : new List<string>();
            //    List<string> lstfax = new List<string>();

            //    if (!string.IsNullOrEmpty(ObjProviders.nonNetworkHospitalDetails.AdministrativeHead_FaxNo))
            //    {
            //        lstfax = ObjProviders.nonNetworkHospitalDetails.AdministrativeHead_FaxNo.Split(',').ToList();
            //    }
            //    else
            //    {
            //        lstfax = null;
            //    }
            //    ContactDetails objContactDetails = new ContactDetails();
            //    if (lstemail.Count() > 0)
            //    {
            //        foreach (var item1 in lstemail)
            //        {
            //            objContactDetails.AdminstrativeHead_EmailId = item1;
            //        }
            //    }
            //    else
            //    {

            //    }
            //    foreach (var item1 in lstcontact)
            //    {
            //        objContactDetails.AdminstrativeHead_ContactNo = item1;
            //    }
            //    if (lstfax != null && lstfax.Count() != 0)
            //    {
            //        foreach (var item1 in lstfax)
            //        {
            //            objContactDetails.AdministrativeHead_FaxNo = item1;
            //        }
            //    }
            //    else
            //    {
            //        lstfax = null;
            //    }
            return ObjProviders;
        }

        public async Task<Provider1> _LoadProviderDashBoards(string TypeVAPT, string StatusIdVAPT, string UserVAPT, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }



        public async Task<Provider1> EmpanelmentSections(string SectionIDVAPT, string _providerIDVAPT, string _providerTypeVAPT, string StatusIDVAPT, string TypeVAPT, string ProviderRefNoVAPT, string EmpanelmentSectionIDVAPT, string WorkItemNoVAPT, string FirstTimeVAPT, string UniqueProviderIDVAPT, string SearchTypeVAPT, string GuestUserRoleVAPT, string EditTypeForProviderVAPT, string CreatedRoleVAPT, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<Provider1> GetAllFlowsAuditLogOfProvider(string provideridVAPT, ApiContext context)
        {
            Provider1 NNReg = new Provider1();
            Providers NNRegT = new Providers();
            NNReg.Providerobj.Add(NNRegT);
            NNReg.Status = BusinessStatus.Ok;
            return NNReg;

        }

        public async Task<ProviderDeEmpanelmentL> ProviderDeEmpanelment(string ProviderIdVAPT, string WorkFlowIdVAPT, string StatusIdVAPT, string UserVAPT, string TypeVAPT, string DeoActionVAPT, ApiContext context)
        {
            ProviderDeEmpanelmentL DeEmp = new ProviderDeEmpanelmentL();
            ProviderDeEmpanelment DeEmpT = new ProviderDeEmpanelment();
            DeEmpT.DateOfRequest = "12/01/2020";
            DeEmpT.HospitalID = "012018000653";
            DeEmpT.ProviderName = "Bapuji hospital";
            DeEmpT.RequestedBy = "allrole";
            DeEmpT.Status = "Provider DeEmpanelled";
            DeEmp.ProvDeEmp.Add(DeEmpT);
            DeEmp.Status = BusinessStatus.Ok;
            return DeEmp;
        }

        public async Task<VoluntaryTerminationL> VoluntaryTermination(string StatusIdVAPT, string TerminationIDVAPT, string UserVAPT, string ProviderIdVAPT, string WorkItemNoVAPT, string TerminationLetterVAPT, string portalletterVAPT, ApiContext context)
        {
            VoluntaryTerminationL VolunTermn = new VoluntaryTerminationL();
            VoluntaryTermination VolunTermnT = new VoluntaryTermination();
            VolunTermnT.ProviderStatus = "1we32";
            VolunTermnT.ProviderName = "pending";
            VolunTermnT.ProviderID = " XYZ ";
            VolunTermnT.HospitalID = " we23t ";
            VolunTermnT.StatusID = "12/01/2020";
            VolunTermnT.CreatedDateTime = "09/08/2019";
            VolunTermnT.User = "SS Hospital";
            VolunTermnT.WorkItemNo = "9876";
            VolunTermn.VolTerm.Add(VolunTermnT);
            VolunTermn.Status = BusinessStatus.Ok;
            return VolunTermn;
        }

        public async Task<ClaimTaskGridL> ClaimTaskGrid(string value, string claimType, ApiContext context)
        {
            ClaimTaskGridL ClTaskGrid = new ClaimTaskGridL();
            ClaimTaskGrid ClTaskGridT = new ClaimTaskGrid();            
            ClTaskGridT.Flag = true;
            ClTaskGrid.ClaimTask.Add(ClTaskGridT);
            ClTaskGrid.Status = BusinessStatus.Ok;
            return ClTaskGrid;
        }



        public async Task<GetTPAProviderSecBL> GetTPAForProviderSectionB(ApiContext context)
        {
            GetTPAProviderSecBL GetTPA = new GetTPAProviderSecBL();
            GetTPAProviderSecB GetTPAT = new GetTPAProviderSecB();
            GetTPAT.ID = "345678";
            GetTPAT.Value = " NIC ";
            GetTPA.TPAProvSecB.Add(GetTPAT);
            GetTPA.Status = BusinessStatus.Ok;
            return GetTPA;
        }

        public async Task<GetTPAProviderSecBL> GetMstGovernmentschemes(ApiContext context)
        {
            GetTPAProviderSecBL GetTPA = new GetTPAProviderSecBL();
            GetTPAProviderSecB GetTPAT = new GetTPAProviderSecB();
            GetTPAT.ID = "345678";
            GetTPAT.Value = " NIC ";
            GetTPA.TPAProvSecB.Add(GetTPAT);
            GetTPA.Status = BusinessStatus.Ok;
            return GetTPA;
        }

        public async Task<InsertSectionBL> InsertSectionB(Providers ObjProviders, string DeEmpaneledFile, string Deempanelledfilename, ApiContext context)
        {
            InsertSectionBL InsSecB = new InsertSectionBL();
            InsertSectionB InsSecBT = new InsertSectionB();
            InsSecBT.count = 1;
            InsSecBT.result = "result";
            InsSecB.SecB.Add(InsSecBT);
            InsSecB.Status = BusinessStatus.Ok;
            return InsSecB;
        }

        public async Task<InsertSectionBL> ITEnablement(Providers ObjProviders, ApiContext context)
        {
            InsertSectionBL InsSecB = new InsertSectionBL();
            InsertSectionB InsSecBT = new InsertSectionB();
            InsSecBT.count = 1;
            InsSecBT.result = "result";
            InsSecB.SecB.Add(InsSecBT);
            InsSecB.Status = BusinessStatus.Ok;
            return InsSecB;
        }

        public async Task<InsertSectionBL> InsertSectionD(Providers ObjProviders, ApiContext context)
        {
            InsertSectionBL InsSecB = new InsertSectionBL();
            InsertSectionB InsSecBT = new InsertSectionB();
            InsSecBT.count = 1;
            InsSecBT.result = "result";
            InsSecB.SecB.Add(InsSecBT);
            InsSecB.Status = BusinessStatus.Ok;
            return InsSecB;
        }

        public async Task<InsertSectionBL> InsertSectionE(Providers objProvider, ApiContext context)
        {
            InsertSectionBL InsSecB = new InsertSectionBL();
            InsertSectionB InsSecBT = new InsertSectionB();
            InsSecBT.count = 1;
            InsSecBT.result = "result";
            InsSecB.SecB.Add(InsSecBT);
            InsSecB.Status = BusinessStatus.Ok;
            return InsSecB;
        }
        public async Task<sectionFEmpanelmentL> sectionFEmpanelment(Providers objProvider, string Pancardfile, string Pancardfilename, string fileIndex, string FileName, ApiContext context)
        {
            sectionFEmpanelmentL sectionF = new sectionFEmpanelmentL();
            sectionFEmpanelment sectionFT = new sectionFEmpanelment();           
            sectionFT.count = 1;
            sectionFT.result = " result";
            sectionF.SecF.Add(sectionFT);
            sectionF.Status = BusinessStatus.Ok;
            return sectionF;
        }
        public async Task<sectionFEmpanelmentL> SectionGEmpanelment(Providers objProvider, ApiContext context)
        {
            sectionFEmpanelmentL sectionF = new sectionFEmpanelmentL();
            sectionFEmpanelment sectionFT = new sectionFEmpanelment();
            sectionFT.count = 1;
            sectionFT.result = " result";
            sectionF.SecF.Add(sectionFT);
            sectionF.Status = BusinessStatus.Ok;
            return sectionF;
        }
        public async Task<InsertSectionH> InsertSectionH(ProviderSectionH ProviderSectionH, ApiContext context)
        {

            InsertSectionH SectionHT = new InsertSectionH();
           
            SectionHT.result = "result";
            
            SectionHT.Status = BusinessStatus.Ok;
            return SectionHT;
        }
        public async Task<sectionFEmpanelmentL> SectionIEmpanelment(Providers objProvider, ApiContext context)
        {
            sectionFEmpanelmentL sectionF = new sectionFEmpanelmentL();
            sectionFEmpanelment sectionFT = new sectionFEmpanelment();
            sectionFT.count = 1;
            sectionFT.result = " result";
            sectionF.SecF.Add(sectionFT);
            sectionF.Status = BusinessStatus.Ok;
            return sectionF;
        }
        public async Task<sectionFEmpanelmentL> SectionJEmpanelment(Providers objProvider, ApiContext context)
        {
            sectionFEmpanelmentL sectionF = new sectionFEmpanelmentL();
            sectionFEmpanelment sectionFT = new sectionFEmpanelment();
            sectionFT.count = 1;
            sectionFT.result = " result";
            sectionF.SecF.Add(sectionFT);
            sectionF.Status = BusinessStatus.Ok;
            return sectionF;
        }
        public async Task<TDSVersionL> LoadTDSDetails(string TDSVersionID, string ActionType, ApiContext context)
        {
            TDSVersionL Version = new TDSVersionL();
            TDSVersion VersionT = new TDSVersion();
            Version.TDS.Add(VersionT);
            Version.Status = BusinessStatus.Ok;
            return Version;

        }

       

        public async Task<Provider1> GuestRoleEmpanelmentApplication(string StatusIDVAPT, string GuestRoleVAPT, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<Provider1> GetRecordsByStatusforPortalRenewal(int StatusId, string User, string Type, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<GetEmpanelmentDocketL> GetEmpanelmentDocket(string StatusIdVAPT, string UserVAPT, string ReferenceNoVAPT, string TypeVAPT, string WorkItemNoVAPT, ApiContext context)
        {
            GetEmpanelmentDocketL Dock = new GetEmpanelmentDocketL();
            GetEmpanelmentDocket docket = new GetEmpanelmentDocket();
            Dock.Docket.Add(docket);
            Dock.Status = BusinessStatus.Ok;
            return Dock;

        }
       
        //////public async Task<GetEmpanelmentDocketsL> EmpanelD(ProviderDocketDetails ProviderDocketDetails, string UploadedFiles, string DeoAction, WorkFlowTemp workFlowTemp, string NextStateName, string completedtime, string dispatchtime, string receivedtime, string CompletedDateTime, ApiContext context)
        //////{
        //////    GetEmpanelmentDocketsL Doc = new GetEmpanelmentDocketsL();
        //////    GetEmpanelmentDockets DocT = new GetEmpanelmentDockets();
        //////    DocT.DockDeta.Type = " ";
        //////    DocT.DockDeta.dispatchtime = "12/02/2020";
        //////    DocT.DockDeta.receiveddate = "12/01/2020";
        //////    //DocT.DockDeta.DispatchDetails = "";
        //////    DocT.DockDeta.receiveddate = "02/03/2018";
        //////    //DocT.DockDeta.WorkFlowID = "1927";
        //////    DocT.DockDeta.DocketStatus = "";
        //////    DocT.DockDeta.StatusName = " ok";
        //////    DocT.DockDeta.UserName = "DEO";
        //////    DocT.Workflow.StateName = "Kerala";
        //////    // DocT.Workflow.Id = "4";
        //////    return DocT;


        //////}
        public async Task<Provider1> ProviderEmpanelment(string SectionIDVAPT, string providerIdVAPT, string ReqTypeVAPT, string StatusIdVAPT, string TypeVAPT, string ProviderRefNoVAPT, string UserVAPT, string WorkItemNoVAPT, string SearchTypeVAPT, string GuestRoleVAPT, string EditTypeForProviderVAPT, ApiContext context)
        {

            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<SaveEmpanelmentDetailsL> SaveEmpanelmentDetails(Providers objProviders, string Files, string AccreditationFiles, ApiContext context)
        {
            SaveEmpanelmentDetailsL Save = new SaveEmpanelmentDetailsL();
            SaveEmpanelmentDetails SaveT = new SaveEmpanelmentDetails();           
            Save.SaveEmpanel.Add(SaveT);
            Save.Status = BusinessStatus.Ok;
            return Save;
        }
        public async Task<sectionFEmpanelmentL> ReferenceID(Providers providers, ApiContext context)
        {
            sectionFEmpanelmentL sectionF = new sectionFEmpanelmentL();
            sectionFEmpanelment sectionFT = new sectionFEmpanelment();
            sectionFT.count = 1;
            sectionFT.result = " result";
            sectionF.SecF.Add(sectionFT);
            sectionF.Status = BusinessStatus.Ok;
            return sectionF;
        }
        public async Task<SectionWiseInspectionL> SectionWiseInspection(string CurrentSectionName, int? ProviderID, string NavigateSectionName, string ProviderRefNo, ApiContext context)
        {
            SectionWiseInspectionL Inspection = new SectionWiseInspectionL();
            SectionWiseInspection InspectionT = new SectionWiseInspection();
            Inspection.SecIns.Add(InspectionT);
            Inspection.Status = BusinessStatus.Ok;
            return Inspection;
        }
        public async Task<InspectionDetailsByAllSectionsL> InspectionDetailsByAllSections(Providers objProviders, string DMSReferenceNumber, string FileIndex, string FileName, ApiContext context)
        {
            InspectionDetailsByAllSectionsL AllSections = new InspectionDetailsByAllSectionsL();
            InspectionDetailsByAllSections AllSectionsT = new InspectionDetailsByAllSections();
            AllSections.AllSec.Add(AllSectionsT);
            AllSections.Status = BusinessStatus.Ok;
            return AllSections;
        }
        public async Task<ApplicationScrutinyL> ApplicationScrutiny(Providers objProviders, string StateName, string Remarks, ApiContext context)
        {
            ApplicationScrutinyL AppScru = new ApplicationScrutinyL();
            ApplicationScrutiny AppScruT = new ApplicationScrutiny();
            AppScru.Scrunity.Add(AppScruT);
            AppScru.Status = BusinessStatus.Ok;
            return AppScru;
        }
        public async Task<PendingPhysicalVerificationL> PendingPhysicalVerification(Providers objProviders, string StateName, string Remarks, string PhysicalVerified, string Guestuserremarks, string Guestuserstatustext, ApiContext context)
        {
            PendingPhysicalVerificationL Verification = new PendingPhysicalVerificationL();
            PendingPhysicalVerification VerificationT = new PendingPhysicalVerification();
            VerificationT.count = 1;
            Verification.PhysicalVer.Add(VerificationT);
            Verification.Status = BusinessStatus.Ok;
            return Verification;
        }
        public async Task<Provider1> LoadProviderDashBoardsForPortalRenewal(string TypeVAPT, string StatusIdVAPT, string UserVAPT, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        //public async Task<DEOUserGridData> GridModel(string ID, ApiContext context)
        //{
        //    DEOUserGridData DEOUser = new DEOUserGridData();
        //    DEOUser.GridModel.ClaimNo = "098765876543";
        //    DEOUser.GridModel.CorporateName = "NIC";
        //    DEOUser.GridModel.IsValid = true;
        //    DEOUser.GridModel.Qualification = "BA";
        //    //DEOUser.GridModel.RequestAmt = 100000;
        //    return DEOUser;
        //}
        public async Task<UploadHomeReportL> UploadHomeReport(string Name, ApiContext context)
        {
            UploadHomeReportL Home = new UploadHomeReportL();
            UploadHomeReport HomeT = new UploadHomeReport();
            HomeT.fileName = "";
            HomeT.filePath = " ";
            Home.Upload.Add(HomeT);
            return Home;
        }

        public async Task<CheckProviderNameExistsL> CheckProviderExist(string ProviderName, ApiContext context)
        {
            CheckProviderNameExistsL NameExist = new CheckProviderNameExistsL();
            CheckProviderNameExists NameExistT = new CheckProviderNameExists();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;
        }

        public async Task<DuplicateExistByStateL> DuplicateExistByState(string ProviderName, int? StateID, int? DistrictID, int? AreaID, int? PincodeID, string ProviderID, string Address, ApiContext context)
        {
            DuplicateExistByStateL NameExist = new DuplicateExistByStateL();
            DuplicateExistByState NameExistT = new DuplicateExistByState();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;
        }
        public async Task<IsProviderGroupExistL> IsProviderGroupExist(string GroupName, decimal GroupID, ApiContext context)
        {
            IsProviderGroupExistL NameExist = new IsProviderGroupExistL();
            IsProviderGroupExist NameExistT = new IsProviderGroupExist();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;
        }
        public async Task<IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeIDL> IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeID(string ProviderName, int? StateID, int? DistrictID, int? AreaID, int? PincodeID, string ProviderID, string Address, ApiContext context)
        {
            IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeIDL NameExist = new IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeIDL();
            IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeID NameExistT = new IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeID();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;
        }
        public async Task<IsIIBCodeExistL> IIBCodeExist(string IIBCode, int? ProviderID, ApiContext context)
        {
            IsIIBCodeExistL NameExist = new IsIIBCodeExistL();
            IsIIBCodeExist NameExistT = new IsIIBCodeExist();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;
        }
        public async Task<IsProviderPartyCodeExistL> ProviderPartyCodeExist(string PartyCode, int? ProviderID, ApiContext context)
        {
            IsProviderPartyCodeExistL NameExist = new IsProviderPartyCodeExistL();
            IsProviderPartyCodeExist NameExistT = new IsProviderPartyCodeExist();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;

        }
        public async Task<SearchModelL> SearchGrid(SearchModel SearchModel, ApiContext context)
        {
            SearchModelL Grid = new SearchModelL();
            SearchModel GridT = new SearchModel();
            Grid.SGrid.Add(GridT);
            return Grid;
        }
        public async Task<validateRenewalConstraintsL> validateRenewalConstraints(int ProviderId, ApiContext context)
        {
            validateRenewalConstraintsL Validate = new validateRenewalConstraintsL();
            validateRenewalConstraints ValidateT = new validateRenewalConstraints();
            Validate.valRenewal.Add(ValidateT);
            return Validate;
        }
        public async Task<GetProviderNameL> GetProvidersName(string ProviderName, ApiContext context)
        {
            GetProviderNameL PName = new GetProviderNameL();
            GetProviderName PNameT = new GetProviderName();
            PName.ProName.Add(PNameT);
            return PName;
        }
        public async Task<GetDistrictsByStateL> GetDistrictsByState(int StateId, ApiContext context)
        {
            GetDistrictsByStateL District = new GetDistrictsByStateL();
            GetDistrictsByState DistrictT = new GetDistrictsByState();
            District.DistByState.Add(DistrictT);
            return District;
        }
        public async Task<GetCitiesByDistrictL> GetCitiesByDistrict(int DistrictID, ApiContext context)
        {
            GetCitiesByDistrictL City = new GetCitiesByDistrictL();
            GetCitiesByDistrict CityT = new GetCitiesByDistrict();
            City.CityByDist.Add(CityT);
            return City;
        }
        //public async Task<GenerateExcelForSearchProvider> GenerateExcel(SearchModel SearchModel, ApiContext context)
        //{
        //    GenerateExcelForSearchProvider GenerateEx = new GenerateExcelForSearchProvider();
        //    GenerateEx.Status = BusinessStatus.Ok;
        //    return GenerateEx;
        //}
        public async Task<GetProviderNameSmartSearchL> GetProviderNameSmartSearch(string ProviderName, ApiContext context)
        {
            GetProviderNameSmartSearchL Search = new GetProviderNameSmartSearchL();
            GetProviderNameSmartSearch SearchT = new GetProviderNameSmartSearch();
            Search.SmartSearch.Add(SearchT);
            Search.Status = BusinessStatus.Ok;
            return Search;
        }

        public async Task<Provider1> NonNetworkHospitalss(string WorkItemNo, string ProviderName, string HospitalIDs, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<GetPhysicalVerificationReportL> PhysicalVerificationReport(Providers objProviders, string DMSReferenceNumber, string FileIndex, string StateName, string Remarks, string InspectionDateTime, ApiContext context)
        {
            GetPhysicalVerificationReportL NameExist = new GetPhysicalVerificationReportL();
            GetPhysicalVerificationReport NameExistT = new GetPhysicalVerificationReport();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;
            return NameExist;

        }
        public async Task<GetGenerateMOUL> GenerateMOU(Providers objProviders,  string MouEffDetails, string StateName, string Remarks, ApiContext context)
        {
            GetGenerateMOUL NameExist = new GetGenerateMOUL();
            GetGenerateMOU NameExistT = new GetGenerateMOU();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;
            return NameExist;


        }
        public async Task<GetMailSendToProviderForMOUL> MailSendToProviderForMOU(string ProviderID, string MailStatusID, string Fromdate, string Todate, ApiContext context)
        {
            GetMailSendToProviderForMOUL NameExist = new GetMailSendToProviderForMOUL();
            GetMailSendToProviderForMOU NameExistT = new GetMailSendToProviderForMOU();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;

        }
        public async Task<GetPendingMOUL> PendingMOU(Providers objProviders, string StateName, string Remarks, string CommitteeFilepath, string CommitteeFileName, ApiContext context)
        {
            GetPendingMOUL NameExist = new GetPendingMOUL();
            GetPendingMOU NameExistT = new GetPendingMOU();
            NameExistT.ProviderName = true;
            NameExist.CheckProviderExist.Add(NameExistT);
            NameExist.Status = BusinessStatus.Ok;

            return NameExist;

        }
        public async Task<ProviderWelcomeKit1> LoadWelcomeGridNextPage(string providerId, int? Page, ApiContext context)
        {

            ProviderWelcomeKit1 result = new ProviderWelcomeKit1();
            ProviderWelcomeKit response = new ProviderWelcomeKit();
            result.ProviderWelcomeKit1Obj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;

        }

        public async Task<NonNetworkHospitalRegistrationL> NonNetworkHospitalRegistration(ApiContext context)
        {
            NonNetworkHospitalRegistrationL NNReg = new NonNetworkHospitalRegistrationL();
            NonNetworkHospitalRegistration NNRegT = new NonNetworkHospitalRegistration();
            NNReg.NonNetwork.Add(NNRegT);
            NNReg.Status = BusinessStatus.Ok;
            return NNReg;


        }


        public async Task<Provider1> SaveNonnetworkHospital(Providers objproviders, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<Provider1> ShowProviderDetailsWithOutIIBCode(ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> LoadHospitalDetailsForIIBID(decimal? ProviderID, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<Provider1> ModifyProviderSearchGrid(Providers Objproviders, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<BulkSOC1> BulkSOCGrid(string TypeName, string MasterType, int OrgID, decimal SOC_VersionID, string FileType, ApiContext context)
        {
            BulkSOC1 SOC = new BulkSOC1();
            BulkSOC SOCT = new BulkSOC();
            SOC.BulkSOCobj.Add(SOCT);
            SOC.Status = BusinessStatus.Ok;
            return SOC;
        }

        public async Task<ProviderWelcomeKit1> _LoadWelcomeKitGrid(int providerID, ApiContext context)
        {
            ProviderWelcomeKit1 result = new ProviderWelcomeKit1();
            ProviderWelcomeKit response = new ProviderWelcomeKit();
            result.ProviderWelcomeKit1Obj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<WCkitGeneration1> WelcomekitGeneration(int providerid, ApiContext context)
        {
            WCkitGeneration1 result = new WCkitGeneration1();
            WCkitGeneration response = new WCkitGeneration();
            result.WCkitGeneration1Obj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<GradeByCategoryandscore1> GetGradeByCategoryandscore(int? TypeID, int? CategoryID, string Score, int ProviderID, ApiContext context)
        {
            GradeByCategoryandscore1 result = new GradeByCategoryandscore1();
            GradeByCategoryandscore response = new GradeByCategoryandscore();
            result.WCkitGeneration1Obj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> AutoCompleteProviderDetails(string ProviderName, string ProviderId, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> GetDraftRecords(string Status, string User, string Type, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<CheckProviderNameExistsL> CreateRoleAndUserForEmpanelledProvider(string HospitalID, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<RoleModelDTO> ConfigureRoleForDisputeCommunication(OrganisationModel objOrganisationModel, string HospitalID, ApiContext context)
        {
            RoleModelDTO result = new RoleModelDTO();
            RoleModel response = new RoleModel();
            result.RModel.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;

        }
        public async Task<GetOfficeIdL> GetOfficeIdByOrganizationId(decimal orgid, ApiContext context)
        {
            GetOfficeIdL result = new GetOfficeIdL();
            GetOfficeId response = new GetOfficeId();
            result.OfficeIdObj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> NonNetworkHospitals(string WorkItemNo, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> _NonNetworkHospitalsPage(int? Page, string ProviderName, string HospitalIDs, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        //public async Task<Provider1> NonNetworkHospitalRegistration(string WorkItemNo, ApiContext context)
        //{
        //    Provider1 result = new Provider1();
        //    Providers response = new Providers();
        //    result.Providerobj.Add(response);
        //    result.Status = BusinessStatus.Ok;
        //    return result;
        //}
        public async Task<Provider1> UpdateNonNetworkHospital(Providers objProviders, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<CheckProviderNameExistsL> IsRegistrationNoUnique(string RegistrationNo, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<CheckProviderNameExistsL> IsAdminstrativeHead_NameUnique(string AdminstrativeHead_Name, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<CheckProviderNameExistsL> IsAdminstrativeHead_EmailIdUnique(string AdminstrativeHead_EmailId, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<CheckProviderNameExistsL> IsAdminstrativeHead_ContactNoUnique(string AdminstrativeHead_ContactNo, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<CheckProviderNameExistsL> IsAdministrativeHead_FaxNoUnique(string AdministrativeHead_FaxNo, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<CheckProviderNameExistsL> IsPanNoUnique(string PANno, string ProviderID, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<CheckProviderNameExistsL> IsIFSCCodeUnique(string IFSCCode, string ProviderID, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<CheckProviderNameExistsL> IsAccountNoUnique(string AccountNo, string ProviderID, string BankName, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<Provider1> GridForBankDetails(string AccountNo, string BankName, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<CheckProviderNameExistsL> DecisiononWatchlistPendingForProvider(int? ProviderID, string HospitalID, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }

        //public Dictionary<bool, string> GenerateExcelForWatchList(string FileName)
        //{
        //    Dictionary<bool, string> returnvariable = new Dictionary<bool, string>();
        //    try
        //    {

        //        List<tblProvider> objProviders = iProviderMgtRepository.GenerateExcelForWatchList();
        //        List<string> lstHeader = new List<string>();
        //        lstHeader.Add("Hospital ID");
        //        lstHeader.Add("Provider Name");
        //        lstHeader.Add("Address");
        //        lstHeader.Add("City");
        //        lstHeader.Add("District");
        //        lstHeader.Add("State");
        //        lstHeader.Add("Pincode");
        //        lstHeader.Add("Provider Status");
        //        lstHeader.Add("Action(Add/Remove)");
        //        lstHeader.Add("Remarks");

        //        List<tblProvider> lstroommapping = new List<tblProvider>();
        //        List<string> lstColumnValues = new List<string>();



        //        if (objProviders == null || objProviders.Count() == 0)
        //        {
        //            returnvariable.Add(true, "ExcelDataNotAvailable");
        //            return returnvariable;
        //        }

        //        #region Excel Generation Code
        //        HSSFWorkbook workbook = new HSSFWorkbook();
        //        MemoryStream memoryStream = new MemoryStream();
        //        DataSet repds = lstroommapping.ToDataSet("WatchList Bulk");
        //        HSSFSheet sheets = (NPOI.HSSF.UserModel.HSSFSheet)workbook.CreateSheet("WatchList Bulk");


        //        HSSFRow headerRow = (NPOI.HSSF.UserModel.HSSFRow)sheets.CreateRow(0);
        //        int columnOrdinal = 0;
        //        foreach (var item in lstHeader)
        //        {
        //            headerRow.CreateCell(columnOrdinal).SetCellValue(item);
        //            columnOrdinal++;
        //        }
        //        int rowIndex = 1;

        //        for (int i = 0; i < objProviders.Count(); i++)
        //        {

        //            HSSFRow dataRow = (NPOI.HSSF.UserModel.HSSFRow)sheets.CreateRow(rowIndex);

        //            dataRow.CreateCell(0).SetCellValue(objProviders[i].HospitalID);
        //            dataRow.CreateCell(1).SetCellValue(objProviders[i].ProviderName);
        //            dataRow.CreateCell(2).SetCellValue(objProviders[i].Address);
        //            dataRow.CreateCell(3).SetCellValue(objProviders[i].tblMstCity.CityName);
        //            dataRow.CreateCell(4).SetCellValue(objProviders[i].tblMstDistrict.DistrictName);
        //            dataRow.CreateCell(5).SetCellValue(objProviders[i].tblMstState.StateName);
        //            dataRow.CreateCell(6).SetCellValue(objProviders[i].tblMstArea.AreaCode);
        //            if (objProviders[i].StatusID == 13)
        //            {
        //                dataRow.CreateCell(7).SetCellValue("Provider Empanelled");
        //            }
        //            else
        //            {
        //                dataRow.CreateCell(7).SetCellValue("Provider Watchlisted");
        //            }
        //            dataRow.CreateCell(8);
        //            dataRow.CreateCell(9);


        //            rowIndex++;
        //        }

        //        workbook.Write(memoryStream);
        //        memoryStream.Flush();
        //        #endregion


        //        string FilePath = ConfigurationManager.AppSettings["FilePath"];
        //        string directryPath = System.Web.HttpContext.Current.Server.MapPath(FilePath);

        //        if (System.IO.File.Exists(directryPath + "\\" + FileName + ".xls"))
        //        {
        //            System.IO.File.Delete(directryPath + "\\" + FileName + ".xls");
        //        }
        //        FileStream Stream = new FileStream(directryPath + "\\" + FileName + ".xls", FileMode.Create);
        //        Stream.Write(memoryStream.GetBuffer(), 0, memoryStream.GetBuffer().Length);
        //        Stream.Close();
        //        Stream.Dispose();

        //        returnvariable.Add(true, "ExcelDataAvailable");
        //        return returnvariable;
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonException.HandleException(ex, CrossCutting_Constants.ControllerLogicPolicy);
        //        returnvariable.Add(false, "ExcelDataNotAvailable");
        //        return returnvariable;
        //    }
        //}

        public async Task<CheckProviderNameExistsL> UploadWatchListBulk(string FileName, string Filepath, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();

            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;

            return result;
        }
        public async Task<Provider1> _LoadSearchedProviders(int? Page, string StateID, string DistrictID, string CityID, string ProviderName, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> GetProviderDetails(string ProviderID, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> LoadVoluntaryTerminationDEO_NextPage(int? Page, string StatusId, string User, string Id, string Type, string WorkItemNo, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }

        public async Task<ProviderTerminationListL> _LoadVoluntaryTerminationGridNextPage(int? Page, string StatusId, string User, string TerminationLetter, ApiContext context)
        {
            ProviderTerminationListL result = new ProviderTerminationListL();
            ProviderTerminationList response = new ProviderTerminationList();
            result.TerminationList.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> SaveVoluntaryTermination(Providers providerDetails, string stateName, string EffectiveDate, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderTerminationListL> ProviderVoluntaryTerminationGrid(string StatusIdVAPT, ApiContext context)
        {
            ProviderTerminationListL result = new ProviderTerminationListL();
            ProviderTerminationList response = new ProviderTerminationList();
            result.TerminationList.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderTerminationListL> ProviderVoluntaryTerminationGridNextPage(int? Page, string StatusID, ApiContext context)
        {
            ProviderTerminationListL result = new ProviderTerminationListL();
            ProviderTerminationList response = new ProviderTerminationList();
            result.TerminationList.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<CheckProviderNameExistsL> GenerateDispatchLetter(Providers objdispatchdetails, ApiContext context)
        {
            CheckProviderNameExistsL result = new CheckProviderNameExistsL();
            CheckProviderNameExists response = new CheckProviderNameExists();
            result.CheckProviderExist.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        //public async Task<ProviderGradingCategoryL> _getCategoryDetails(GridParams g, ApiContext context)
        //{
        //    ProviderGradingCategoryL result = new ProviderGradingCategoryL();
        //    ProviderGradingCategory response = new ProviderGradingCategory();
        //    result.GradingCategory.Add(response);
        //    result.Status = BusinessStatus.Ok;
        //    return result;
        //}
        public async Task<GetClaimDto> _LoadConfiguredProviderTypes(ApiContext context)
        {
            GetClaimDto result = new GetClaimDto();
            MasDTO response = new MasDTO();
            result.mdata.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<GetClaimDto> _LoadConfiguredProviderCategories(string ProviderTypeId, ApiContext context)
        {
            GetClaimDto result = new GetClaimDto();
            MasDTO response = new MasDTO();
            result.mdata.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> GuestRoleEmpanelmentApplicationNxtPage(string StatusID, string GuestRole, int? Page, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> LoadProviderGridNextPage(int? Page, string StatusId, string Type, string User, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<InwardDetailsL> _LoadEmpanelmentInwardGrid(string InwardType, string WorkflowStatus, string Type, string UserType, ApiContext context)
        {
            InwardDetailsL result = new InwardDetailsL();
            InwardDetails response = new InwardDetails();
            result.InwardD.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<InwardDetailsL> LoadEmpanelmentInwardGridNextPage(int? Page, string InwardType, string WorkflowStatus, string Type, string UserType, ApiContext context)
        {
            InwardDetailsL result = new InwardDetailsL();
            InwardDetails response = new InwardDetails();
            result.InwardD.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> _LoadInvestigationGrid(string TypeVAPT, string StatusIdVAPT, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> _LoadInvestigationGridNextPage(int? Page, string Type, string StatusId, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> Welcomekitletter(int providerid, string printtype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> MOUdispatchedletter(int providerid, string inscmpny, string Statusid, string Fromdate, string Todate, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> GenerateRegretLetter(int providerid, string printtype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> Deempanelmentletter(int providerid, string suspensionid, string printtype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> ShowcauseNotice(int providerid, string suspensionid, string Remarks, string printtype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> suspensionrevocation(int providerid, string suspensionid, string printtype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> temporarysuspension(int providerid, string suspensionid, string printtype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> suspensionrevocationwithwarning(int providerid, string suspensionid, string printtype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> TerminationLetter(int providerid, string TerminationID, string printype, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<SearchModelL> SearchGridNextpage(int? Page, string EntireData, ApiContext context)
        {
            SearchModelL Grid = new SearchModelL();
            SearchModel GridT = new SearchModel();
            Grid.SGrid.Add(GridT);
            Grid.Status = BusinessStatus.Ok;
            return Grid;
        }
        public async Task<WorkFlowTempL> WorkflowDropdown(string Id, string con1, string ProType,ApiContext context)
        {
            WorkFlowTempL result = new WorkFlowTempL();
            WorkFlowTemp response = new WorkFlowTemp();
            result.FlowTemp.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderWorkFlowActivityLogL> DEOInwardWorkItem(string WorkItemNo, string WorkItemNoStatus, string UserType,ApiContext context)
        {
            ProviderWorkFlowActivityLogL result = new ProviderWorkFlowActivityLogL();
            ProviderWorkFlowActivityLog response = new ProviderWorkFlowActivityLog();
            result.FlowActivity.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> DisplayReferenceID(string ProviderReferenceNo, string HospitalID, string StatusID, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderWorkFlowActivityLogL> WorkItemSendToCoOrdinator(ProviderWorkFlowActivityLog objProviderWorkFlowActivityLog, ApiContext context)
        {
            ProviderWorkFlowActivityLogL result = new ProviderWorkFlowActivityLogL();
            ProviderWorkFlowActivityLog response = new ProviderWorkFlowActivityLog();
            result.FlowActivity.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderWorkFlowActivityLogL> GetAllInwardRemarks(string InwardWorkItemNo, ApiContext context)
        {
            ProviderWorkFlowActivityLogL result = new ProviderWorkFlowActivityLogL();
            ProviderWorkFlowActivityLog response = new ProviderWorkFlowActivityLog();
            result.FlowActivity.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<GetClaimDto> GetLetterTypes(ApiContext context)
        {
            GetClaimDto result = new GetClaimDto();
            MasDTO response = new MasDTO();
            result.mdata.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> ProviderBulkprintdata(string lettertype, string inscmpname, string fromdate, string todate, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<Provider1> Providerbulkgridalldata(string LetterType, string inscmpname, string fromdate, string todate, ApiContext context)
        {
            Provider1 result = new Provider1();
            Providers response = new Providers();
            result.Providerobj.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderCategorizationL> ProviderCategorization(ApiContext context)
        {
            ProviderCategorizationL result = new ProviderCategorizationL();
            ProviderCategorization response = new ProviderCategorization();
            result.Categorization.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderCategorizationL> ProviderCategorizationConfigure(int providertypeid,ApiContext context)
        {
            ProviderCategorizationL result = new ProviderCategorizationL();
            ProviderCategorization response = new ProviderCategorization();
            result.Categorization.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderCategorizationL> ProviderCategorizationView(int providertypeid, ApiContext context)
        {
            ProviderCategorizationL result = new ProviderCategorizationL();
            ProviderCategorization response = new ProviderCategorization();
            result.Categorization.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderCategorizationL> SaveCategoryforrespectiveProviderType(int providertypeid, ProviderCategorization objProviderCategorization, ApiContext context)
        {
            ProviderCategorizationL result = new ProviderCategorizationL();
            ProviderCategorization response = new ProviderCategorization(); 
            result.Categorization.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderCategorizationL> saveProviderCategorization(ProviderCategorization objProviderCategorization, ApiContext context)
        {
            ProviderCategorizationL result = new ProviderCategorizationL();
            ProviderCategorization response = new ProviderCategorization();
            result.Categorization.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderGroupsL> LoadProviderGroupGrid(ApiContext context)
        {
            ProviderGroupsL result = new ProviderGroupsL();
            ProviderGroups response = new ProviderGroups();
            result.Provgroups.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderGroupsL> LoadProviderGroupGridNextPage(int? Page,ApiContext context)
        {
            ProviderGroupsL result = new ProviderGroupsL();
            ProviderGroups response = new ProviderGroups();
            result.Provgroups.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        public async Task<ProviderGroupsL> GetAllDataForProviderGroup(ApiContext context)
        {
            ProviderGroupsL result = new ProviderGroupsL();
            ProviderGroups response = new ProviderGroups();
            result.Provgroups.Add(response);
            result.Status = BusinessStatus.Ok;
            return result;
        }
        //public async Task<ProviderGroupsL> _SaveGradingDetails(IEnumerable<GradingParameterStructure> postedValues, ApiContext context)
        //{
        //    ProviderGroupsL result = new ProviderGroupsL();
        //    ProviderGroups response = new ProviderGroups();
        //    result.Provgroups.Add(response);
        //    result.Status = BusinessStatus.Ok;
        //    return result;
        //}

    }



}

