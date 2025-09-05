
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;



//public class 
//{
//    public ()
//    {
//         = new List<>();
//    }
//    public List<>  { get; set; }
//}
namespace iNube.Services.Provider.Models
{
    public class EnvironmentResponse
    {
        public string Dbconnection { get; set; }
    }

    public partial class CustomerSettingsDTO
    {
        public decimal Id { get; set; }
        public decimal? CustomerId { get; set; }
        public string Type { get; set; }
        public string Key { get; set; }
        public string KeyValue { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public decimal? EnvId { get; set; }
    }

    public partial class RequiredErrorResponse
    {
        public new dynamic Errors { get; set; }
    }
    public partial class usp_CommonSearch_Result
    {
        public string WorkItemNo { get; set; }
        public string PatientName { get; set; }
        public string HospitalName { get; set; }
        public string StateName { get; set; }
        public string DistrictName { get; set; }
        public string CityName { get; set; }
        public string InsCompanyName { get; set; }
        public string PolicyNo { get; set; }
        public string ClaimNo { get; set; }
        public string TotalClaimNo { get; set; }
        public string PraposerName { get; set; }
        public string Status { get; set; }
        public string CorporateName { get; set; }
        public string PolicyStartDate { get; set; }
        public string RiskStartDate { get; set; }
        public string RiskEndDate { get; set; }
        public string PolicyEndDate { get; set; }
        public string PolType { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string PinCode { get; set; }
        public string ProviderID { get; set; }
        public string HospitalID { get; set; }
        public string Chapter_No { get; set; }
        public string Chapter_Desc { get; set; }
        public string Group_Code { get; set; }
        public string Group_Desc { get; set; }
        public string ICD10_3_Code { get; set; }
        public string ICD10_3_Code_Desc { get; set; }
        public string ICD10_Code { get; set; }
        public string WHO_Full_Desc { get; set; }
        public string Age { get; set; }
        public Nullable<decimal> InsuredID { get; set; }
        public string EmployeeID { get; set; }
        public string EmpEmailId { get; set; }
        public string Gender { get; set; }
        public string Relationship { get; set; }
        public string UHID { get; set; }
        public string PolicyType { get; set; }
        public string InsCompanyId { get; set; }
        public Nullable<decimal> ProposerID { get; set; }
        public Nullable<decimal> BSI { get; set; }
        public Nullable<decimal> RequestedAmount { get; set; }
        public Nullable<decimal> ApprovedAmount { get; set; }
        public string ProdCode { get; set; }
        public string ProdName { get; set; }
        public string PlanName { get; set; }
        public string WFStatus { get; set; }
        public string PlanEffecDate { get; set; }
        public string PlanCreatedDate { get; set; }
        public Nullable<decimal> PlanID { get; set; }
        public string VersionNo { get; set; }
        public Nullable<decimal> ProductID { get; set; }
        public string ProdType { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> DOA { get; set; }
        public Nullable<System.DateTime> DOD { get; set; }
        public string ClaimIntimationNo { get; set; }
        public Nullable<int> ClaimType { get; set; }
        public Nullable<int> ClaimSubType { get; set; }
        public string ClaimTypeName { get; set; }
        public string ClaimSubTypeName { get; set; }
        public Nullable<System.DateTime> QueryRaisedDate { get; set; }
        public Nullable<System.DateTime> RemainderSentDate { get; set; }
        public Nullable<System.DateTime> IntimationDate { get; set; }
        public string Description { get; set; }
        public string Org_Name { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string LevelDefinition { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDateTime { get; set; }
        public string IsValid { get; set; }
        public string OrgOfficeID { get; set; }
        public string IsActive { get; set; }
        public string OrgnisationType { get; set; }
        public string OrganisationCategory { get; set; }
        public string OrgnisationName { get; set; }
        public string UserNm { get; set; }
        public Nullable<System.DateTime> OrgCreatedDateTime { get; set; }
        public Nullable<int> ClaimAgeCount { get; set; }
        public Nullable<System.DateTime> ClaimReceivedDate { get; set; }
        public Nullable<System.DateTime> ClaimModifiedDate { get; set; }
    }
    public class HospSearchResultModel
    {
        public string Content { get; set; }
        public bool status { get; set; }
        public string HospName { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string ProviderID { get; set; }
        public string Address { get; set; }
        public string PinCode { get; set; }
        public string ContactNo { get; set; }
        public string HospitalID { get; set; }
        public string Landmark { get; set; }
        public Nullable<int> StateID { get; set; }
        public Nullable<int> DistrictID { get; set; }
        public Nullable<int> CityID { get; set; }
        public int AreaID { get; set; }
    }
    public partial class HospitalSearchResponse
    {
        public HospitalSearchResponse()
        {
            HospitalDetails = new List<HospSearchResultModel>();
        }

        public List<HospSearchResultModel> HospitalDetails { get; set; }
    }

    public class ProviderDTO
    {
        public decimal ProviderId { get; set; }
        public string ProviderName { get; set; }
        public int? ProviderTypeId { get; set; }
        public string ProviderRefNo { get; set; }
        public string Address { get; set; }
        public string Landmark { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
        public int? CityId { get; set; }
        public int? PinCodeId { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public string Iibid { get; set; }
        public int? WorkFlowIdTemp { get; set; }
        public string ProviderStatus { get; set; }
        public Guid? WorkFlowId { get; set; }
        public int? StatusId { get; set; }
        public Guid? UserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public bool? IsValid { get; set; }
        public decimal? OrganizationId { get; set; }
        public bool? IsNetwork { get; set; }
        public string HospitalId { get; set; }
        public bool? IsSyncedToPortal { get; set; }
        public string WorkItemNo { get; set; }
        public int? ProviderCategoryId { get; set; }
        public int? ProviderSubCategoryId { get; set; }
        public string UniqueProviderId { get; set; }
        public string GuestUserRole { get; set; }
        public bool? IsSocapplicable { get; set; }
        public bool? IsPpnapplicable { get; set; }
        public string SocDiscountRemarks { get; set; }
        public int? DiscountTypeId { get; set; }
        public decimal? PpnpackageDiscount { get; set; }
        public string Ppnremarks { get; set; }
        public bool? IsDiscountApplicable { get; set; }
        public string TownName { get; set; }
        public int? RenewalCount { get; set; }
        public int? RejectionCount { get; set; }
        public DateTime? RejectionDateTime { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
        public int? CountryId { get; set; }
        public bool? IsIndia { get; set; }
        public int? ZoneId { get; set; }
        public string CreatedByRole { get; set; }
        public string InsuranceCompanyName { get; set; }
        public bool? Portalsubmit { get; set; }
        public bool? PortalRenewal { get; set; }
        public string PartyCode { get; set; }
        public bool? IsBlackListed { get; set; }

    }
    public partial class DTOHospitalSearch
    {
        public string HospitalID { get; set; }
        public string HospitalName { get; set; }
        public string LandMark { get; set; }
        public string HospitalState { get; set; }
        public string HospitalDistrict { get; set; }
        public string HospitalCity { get; set; }
        public string Pincode { get; set; }
        public string WorkitemNo { get; set; }
        public string UHID { get; set; }
        public string ClaimType { get; set; }
    }


    public partial class ProviderSearchModelDTO
    {
        public string Status { get; set; }
        public string ProviderName { get; set; }
        public string ClaimNo { get; set; }
        public string ShortClaimNo { get; set; }
        public string UHID { get; set; }
        public string FirstName { get; set; }
        public string Org_Name { get; set; }
        public string PolicyNo { get; set; }
        public string CorporateName { get; set; }
        public string EmployeeId { get; set; }

        public string PatientName { get; set; }
        public decimal? CorporateID { get; set; }
        //added for claim search
        public Nullable<DateTime> DOAFrom { get; set; }
        public Nullable<DateTime> DOATo { get; set; }
        public Nullable<DateTime> DODFrom { get; set; }
        public Nullable<DateTime> DODTo { get; set; }

        public Nullable<DateTime> DOB { get; set; }

        public Nullable<DateTime> ClaimReceivedFrom { get; set; }
        public Nullable<DateTime> ClaimReceivedTo { get; set; }
        public string UserName { get; set; }
        public string RoleName { get; set; }
        public string IPDNumber { get; set; }
        public string WorkItemNo { get; set; }
    }

    public partial class SearchModelDTO
    {
        public SearchModelDTO()
        {
            searchModel = new List<SearchModel>();
        }
        public List<SearchModel> searchModel { get; set; }

    }

    public partial class MasDTO
    {
        public decimal mID { get; set; }
        public string mValue { get; set; }
        public string mType { get; set; }
        public string ID { get; set; }
        public string Value { get; set; }
        public string user { get; set; }
    }

    public partial class GetClaimDto
    {
        public GetClaimDto()
        {
            mdata = new List<MasDTO>();
        }
        public string mType { get; set; }
        public List<MasDTO> mdata { get; set; }


    }

    public class SearchModel
    {
        public SearchModel()
        {
            _otherChargesGridItems = new List<otherChargesGridItems>();
            _roomChargesGridItems = new List<roomChargesGridItems>();
            _nursingChargesGridItems = new List<nursingChargesGridItems>();
            _dutyDoctorChargesGridItems = new List<dutyDoctorChargesGridItems>();
            _monitorChargesGridItems = new List<monitorChargesGridItems>();


        }
        public string ApplicationID { get; set; }
        public string RohiniCode { get; set; }
        public string CurrentProcess { get; set; }
        public string HospitalType { get; set; }
        public string ProviderName { get; set; }
        public string ProviderCode { get; set; }
        public decimal? ProviderID { get; set; }
        public int? StatusID { get; set; }
        public int StateID { get; set; }
        public string Address { get; set; }
        public int DistrictID { get; set; }
        public int CityID { get; set; }
        public Nullable<int> InsuranceCompanyId { get; set; }
        public string InsuranceCompanyName { get; set; }
        public string ID { get; set; }
        public string HospitalID { get; set; }
        public string IIBID { get; set; }
        public bool? Isnetwork { get; set; }
        public string CurrentProcessName { get; set; }
        public string NetworkType { get; set; }
        public string ProviderStatus { get; set; }
        public string ProviderRefNo { get; set; }
        public string InsuranceCompanyofMOU { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string LstZoneID { get; set; }
        public bool? IsIndia { get; set; }
        public Nullable<int> ZoneID { get; set; }
        public IEnumerable<MasDTO> RoomTypes { get; set; }
        public Nullable<int> ControllID { get; set; }
        public Nullable<int> ProviderTypeID { get; set; }


        public IEnumerable<MasDTO> LstAllStates { get; set; }
        public IEnumerable<MasDTO> LstAllDistricts { get; set; }
        public IEnumerable<MasDTO> LstAllCities { get; set; }
        public IEnumerable<MasDTO> LstSpecialization { get; set; }
        public IEnumerable<MasDTO> LstProviderType { get; set; }


        public IEnumerable<MasDTO> LstAllPrtIns { get; set; }
        public List<roomChargesGridItems> _roomChargesGridItems { get; set; }
        public List<otherChargesGridItems> _otherChargesGridItems { get; set; }
        public List<nursingChargesGridItems> _nursingChargesGridItems { get; set; }
        public List<dutyDoctorChargesGridItems> _dutyDoctorChargesGridItems { get; set; }
        public List<monitorChargesGridItems> _monitorChargesGridItems { get; set; }


        public int? WorkFlowProcessID { get; set; }
        public string WorkFlowStatus { get; set; }
        public IEnumerable<MasDTO> LstWorkFlowProcess { get; set; }

        public string WorkItemNo { get; set; }

    }


    public class roomChargesGridItems
    {
        public decimal TariffStructureID { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> ParentID { get; set; }
    }
    public class otherChargesGridItems
    {
        public decimal TariffStructureID { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> ParentID { get; set; }
    }
    public class nursingChargesGridItems
    {
        public decimal TariffStructureID { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> ParentID { get; set; }
    }
    public class dutyDoctorChargesGridItems
    {
        public decimal TariffStructureID { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> ParentID { get; set; }
    }
    public class monitorChargesGridItems
    {
        public decimal TariffStructureID { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> ParentID { get; set; }
    }



    //moved models 


    //common
    public class Documents
    {
        public string DMSID { get; set; }
        public string Doc_FileType { get; set; }
        public string Doc_Name { get; set; }
        public string Doc_Path { get; set; }
        public decimal DocumentID { get; set; }
        public bool? IsDMSUpload { get; set; }
        public DateTime? ReceivedDateTime { get; set; }
        public string TaggingID { get; set; }
        public string DMSReferenceNumber { get; set; }
        public string IndexNumber { get; set; }
        public string InvestigationFilesIndexNumber { get; set; }

    }
    public class InwardDetailsL
    {
        public InwardDetailsL()
        {
            InwardD = new List<InwardDetails>();
        }
        public List<InwardDetails> InwardD { get; set; }
    }

    public class InwardDetails
    {

        public InwardDetails()
        {
            this.tblInwardDocumentsDetails = new HashSet<InwardDocumentsDetail>();
        }

        public decimal InwardID { get; set; }
        public string WorkItemNo { get; set; }
        public string InwardType { get; set; }
        public string InwardCode { get; set; }
        public string InwardSubCode { get; set; }
        public System.DateTime DateReceive { get; set; }
        public string WorkFlowStatus { get; set; }
        public string NumberOfDocuments { get; set; }
        public Nullable<System.Guid> UserID { get; set; }
        public Nullable<System.DateTime> CreateDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string BusinessType { get; set; }
        public string DepartmentType { get; set; }
        public Nullable<System.DateTime> PhysicalReceivedDateTime { get; set; }
        public string CourierName { get; set; }
        public string PODNumber { get; set; }
        public string SendersName { get; set; }
        public string SendersContactNumber { get; set; }
        public string ModeOfReceiving { get; set; }
        public string PolicyNumber { get; set; }
        public string MemberIDInsurer { get; set; }
        public string UHID { get; set; }
        public string CorporateEmployeeID { get; set; }
        public string ClaimNumber { get; set; }
        public string ClaimType { get; set; }
        public string ClaimIntimationNumber { get; set; }
        public string HospitalName { get; set; }
        public string HospitalID { get; set; }
        public string RequestID { get; set; }
        public string CorporateName { get; set; }
        public string EnrollmentNumber { get; set; }
        public string InsuranceCompany { get; set; }
        public string InsuranceOfficeCode { get; set; }
        public string InsuranceCompanyIssuanceOffice { get; set; }
        public string ProductCode { get; set; }
        public string CourierNumber { get; set; }
        public Nullable<int> ProductType { get; set; }
        public virtual ICollection<InwardDocumentsDetail> tblInwardDocumentsDetails { get; set; }

        public List<MasDTO> LstWorkItemType { get; set; }

        public string DeoRemarks { get; set; }

    }


    public class InwardDocumentsDetail
    {
        public decimal InwardDocID { get; set; }
        public Nullable<decimal> InwardID { get; set; }
        public string DocumentName { get; set; }
        public Nullable<int> DocumentIndex { get; set; }
        public Nullable<System.DateTime> UpdatedDateTime { get; set; }

        public virtual InwardDetails InwardDetail { get; set; }
    }



    //deEmpalment
    public class ProviderWorkFlowActivityLog
    {


        public string Activity { get; set; }
        public int? ActivityStatgeID { get; set; }
        public DateTime? Date { get; set; }
        public string DateinString { get; set; }
        public decimal? DispatchID { get; set; }
        public decimal? ProviderID { get; set; }
        public decimal ProviderWFActivityLogID { get; set; }
        public string Remarks { get; set; }
        public string ProviderName { get; set; }
        public virtual DispatchDetails tblDispatchDetail { get; set; }
        public virtual Providers tblProvider { get; set; }
        public string UserName { get; set; }
        public Nullable<System.Guid> WorkFlowID { get; set; }
        public string WrokFlowStep { get; set; }
        public string DocRefNo { get; set; }
        public string SuspensionID { get; set; }
        public string UserType { get; set; }
        public string InwardWorkItemNo { get; set; }
        public string WorkItemType { get; set; }
        public string AvtivitySubType { get; set; }
        public string InwardType { get; set; }
        public string Action { get; set; }

        public IEnumerable<MasDTO> LstAction { get; set; }

    }
    public class ProviderWorkFlowActivityLogL
    {
        public ProviderWorkFlowActivityLogL()
        {
            FlowActivity = new List<ProviderWorkFlowActivityLog>();
        }
        public List<ProviderWorkFlowActivityLog> FlowActivity { get; set; }
    }

    //docket
    public class DispatchDetails
    {
        public int ProviderID { get; set; }
        public decimal DispatchID { get; set; }

        // [EntlibRequired(MessageTemplate = "Dispatch type cannot be null")]
        public int DispatchTypeID { get; set; }

        //[EntlibRequired(MessageTemplate = "Docket reference ID Type cannot be null")]
        public string DocketRefID { get; set; }

        ////[EntlibRequired]
        // [EntlibStringLength(100, MessageTemplate = "Courier name not exceed 100 characters")]
        public string CourierName { get; set; }

        ////[EntlibRequired]
        //[EntlibStringLength(100, MessageTemplate = "Dispatch number should not be greater than 100")]
        public string DispatchNo { get; set; }

        ////[EntlibRequired]
        // [EntlibStringLength(100, MessageTemplate = "Application Docket number should not be greater than 100")]
        public string ApplicationDocketNo { get; set; }

        public DateTime? DispatchDateTime { get; set; }

        //[EntlibStringLength(100, MessageTemplate = "POD number should not be greater than 100")]
        public string PODNo { get; set; }

        public DateTime? PODDateTime { get; set; }
        public DateTime? CompletedDateTIme { get; set; }
        public string Remarks { get; set; }

        //[EntlibStringLength(100, MessageTemplate = "User Name should not exceed 100 characters")]
        public string UserName { get; set; }
        public string welcomedispatchtime { get; set; }
        public DateTime? CreatedDateTime { get; set; }
    }

    public class ProviderDocketDetails
    {
        public ProviderDocketDetails()
        {
            WorkFlowTemp = new WorkFlowTemp();
        }
        public int StatusIDForProvider { get; set; }
        public decimal ProviderDocketDetailsID { get; set; }
        public string DocketRefID { get; set; }
        public System.Guid Id
        {
            get;
            set;
        }
        //public string ApplicationDocketNo { get; set; }
        public string UploadedFilePath { get; set; }
        //public String DispatchID { get; set; }
        public decimal? DispatchID { get; set; }
        public decimal? ProviderID { get; set; }
        //[EntlibRequired(MessageTemplate = "Provider name cannot be null")]
        //[EntlibStringLength(100, MessageTemplate = "Provider name should not be greater than 100")]
        public string ProviderName { get; set; }
        //[EntlibEmailValidator]
        public string Email { get; set; }
        //[EntlibStringLength(200, MessageTemplate = "Address should not exceed 200 characters")]
        public string Address { get; set; }
        //////[EntlibRequired]
        public int? StateID { get; set; }
        //////[EntlibRequired]
        public int? DistrictID { get; set; }
        // ////[EntlibRequired]
        public int? CityID { get; set; }
        //////[EntlibRequired]
        public int? PinCodeID { get; set; }
        // [EntlibIntegerLength(10, MessageTemplate = "Range should be in between 10-15")]
        public string TelephoneNo { get; set; }
        // [EntlibStringLength(15, MessageTemplate = "Length should not be greater than 15")]
        public string ContactPerson { get; set; }
        // ////[EntlibRequired]
        // [EntlibIntegerLength(10, MessageTemplate = "Invalid mobile number")]
        public string MobileNo { get; set; }
        public int? StatusID { get; set; }
        public string User { get; set; }
        public Nullable<System.Guid> WorkFlowID { get; set; }
        public string SupervisorAction { get; set; }
        public string StatusName { get; set; }
        public string DocketStatus { get; set; }
        public string Remarks { get; set; }
        public string UserName { get; set; }
        public string Type { get; set; }
        public Guid? UserID { get; set; }
        public string DeoAction { get; set; }
        public DateTime? DateOfRequest { get; set; }
        public bool PhysicalDocsReceived { get; set; }
        //  [EntlibStringLength(50, MessageTemplate = "Length should not be greater than 50")]
        public string RequestedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DispatchDetails DispatchDetails { get; set; }
        //[EntlibStringLength(100, MessageTemplate = "Length should not be greater than 100")]
        public string Createdby { get; set; }
        public Nullable<System.DateTime> PhysicalDocReceivedDate { get; set; }
        public Nullable<System.DateTime> CompletedDateTime { get; set; }
        public IEnumerable<MasDTO> LstAllStates { get; set; }
        public IEnumerable<MasDTO> LstAllCountries { get; set; }
        public IEnumerable<MasDTO> LstAllDistricts { get; set; }
        public IEnumerable<MasDTO> LstAllCities { get; set; }
        public IEnumerable<MasDTO> LstAllAreas { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string City { get; set; }

        public string SectionID { get; set; }
        public WorkFlowTemp WorkFlowTemp { get; set; }
        public IEnumerable<MasDTO> ListDocketStatus { get; set; }

        public string WorkItemNo { get; set; }

        public string DMS_RefNo { get; set; } // Added by atheeq

        public string PinCode { get; set; }

        public Nullable<System.DateTime> CompletedDispDateTime { get; set; }
    }
    public class GetEmpanelmentDocketL
    {
        public GetEmpanelmentDocketL()
        {
            Docket = new List<GetEmpanelmentDocket>();
        }
        public List<GetEmpanelmentDocket> Docket { get; set; }
    }
    public class ProviderDocketInbox
    {
        public List<ProviderDocketDetails> lstProviderDocketDetails { get; set; }
        //Required for dynamic loading of controls
        public string DocketStatus { get; set; }
    }



    //empanelmnet
    public class PPNRoomMapping
    {
        public decimal PPNRoomMappingID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public string PPNRoom { get; set; }
        public string HospitalRoomName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<long> HospitalRoom { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }

    }
    public class ProviderAccreditationDetail
    {
        public int ProviderAccreditationID { get; set; }
        public int ProviderID { get; set; }

        // ////[EntlibRequired]
        public string AccrediationName { get; set; }
        public string AccrediationFile { get; set; }
        public string AccrediationFileName { get; set; }

        // ////[EntlibRequired]
        public string BodyName { get; set; }

        //  ////[EntlibRequired]     
        public string ValidPeriod { get; set; }

        //  ////[EntlibRequired]
        public string AccLevels { get; set; }

        //   ////[EntlibRequired]
        public DateTime? EffectiveDate { get; set; }

        //   ////[EntlibRequired]
        public string BoardName { get; set; }

        //    ////[EntlibRequired]
        public DateTime? ExpectedDate { get; set; }

        public string OtherCertificates { get; set; }
        public string UserName { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public bool IsValid { get; set; }
    }
    public class ProviderAction
    {
        public decimal ProviderActionID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public string DEORemarks { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string RejectionRemarks { get; set; }
        public Nullable<decimal> GuestRoleStatus { get; set; }
        public string GuestRejectionStatus { get; set; }
        public string GuestClarificationStatus { get; set; }
        public string GuestRoleStatusText { get; set; }
        public string GuestRejectionStatusText { get; set; }
        public string RejectionFile { get; set; }
        public string RejectionFileName { get; set; }
        public string ClarificationFile { get; set; }
        public string ClarificationFileName { get; set; }
        public string ClarificationRemarks { get; set; }
        public Nullable<decimal> StatusID { get; set; }
        public string ProviderStatus { get; set; }
        public string GuestClarificationRemarks { get; set; }
        public string GuestClarificationFileName { get; set; }
        public string GuestClarificationFile { get; set; }
        public string GuestReconsiderationRemarks { get; set; }
        public string GuestReconsiderationFileName { get; set; }
        public string GuestReconsiderationFile { get; set; }



    }
    public class ProviderApplication
    {
        public decimal ProviderApplicationID { get; set; }
        public decimal ProviderID { get; set; }
        public string ProviderRefNo { get; set; }
        public int? RequestedDate { get; set; }
        public string Status { get; set; }

        public int? ApplicationTypeID { get; set; }
        public Nullable<decimal> StatusID { get; set; }


        public bool? Phy_VerificationRequired { get; set; }
        public bool ReviseSOCAccepted { get; set; }
        public bool ReviseSOCRejected { get; set; }
        //////[EntlibRequired]
        public string VerificationType { get; set; }
        public int? VerificationTypeID { get; set; }

        public int FEVerificationName { get; set; }
        public int EAVerificationName { get; set; }

        //////[EntlibRequired]
        public int? VerificationNameID { get; set; }


        public int? EmpAppVerifiedID { get; set; }
        public string DEORemarks { get; set; }
        public string RejectionRemarks { get; set; }
        public string ClarificationRemarks { get; set; }

        // ////[EntlibRequired]
        public int? AssignGradeID { get; set; }
        // ////[EntlibRequired]
        public string EmpRemark { get; set; }
        // ////[EntlibRequired]
        public int? EmpSOCTariffID { get; set; }
        // ////[EntlibRequired]
        public string EmpSOCRemarks { get; set; }

        //  ////[EntlibRequired]
        public int? InspectionDoneBy { get; set; }

        // ////[EntlibRequired]
        public string InspectorName { get; set; }

        //////[EntlibRequired]
        public string InspectorRemarks { get; set; }

        // ////[EntlibRequired]
        public DateTime? InspectionDateTime { get; set; }

        // ////[EntlibRequired]
        public string FinalReviewRemarks { get; set; }

        public string FinalReviewUploadedFIle { get; set; }

        public DateTime? CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public bool? IsValid { get; set; }

        public string DMSReferenceNumber { get; set; }
        public string FileIndex { get; set; }
        public string ScoreConfigured { get; set; }
        public string GradeConfigured { get; set; }
        public string ManualScoreConfigured { get; set; }
        public string ManualGradeConfigured { get; set; }
        public string ManualFile { get; set; }
        public string ManualFileName { get; set; }

        public string OrgName { get; set; }
    }
    //public class GridParams
    //{
    //    //
    //    // Summary:
    //    //     Default constructor for GridParams, sets Paging to true
    //    public GridParams();

    //    //
    //    // Summary:
    //    //     The requested page
    //    public int Page { get; set; }
    //    //
    //    // Summary:
    //    //     Page size
    //    public int? PageSize { get; set; }
    //    //
    //    // Summary:
    //    //     Properties names to sort by
    //    public string[] SortNames { get; set; }
    //    //
    //    // Summary:
    //    //     Sort directions for the SortNames
    //    public string[] SortDirections { get; set; }
    //    //
    //    // Summary:
    //    //     Grouped columns
    //    public string[] Groups { get; set; }
    //    //
    //    // Summary:
    //    //     Group columns headers
    //    public string[] Headers { get; set; }
    //    //
    //    // Summary:
    //    //     Enable paging, default is true
    //    public bool Paging { get; set; }
    //    //
    //    // Summary:
    //    //     Grid columns string
    //    public string Cs { get; set; }
    //    //
    //    // Summary:
    //    //     Grid columns; if it has value it will override SortNames, SortDirections, Groups,
    //    //     Headers
    //    public Column[] Columns { get; set; }
    //    //
    //    // Summary:
    //    //     Key for the item to be loaded
    //    public string Key { get; set; }
    //}
    public class ProviderBank
    {
        public decimal ProviderBankID { get; set; }

        public int ProviderID { get; set; }

        // ////[EntlibRequired]
        public string ServiceTaxNo { get; set; }

        ////[EntlibRequired]
        //[EntlibStringLength(10, MessageTemplate = "Length should not be greater than 10")]
        public string PANno { get; set; }

        ////[EntlibRequired]
        //[EntlibStringLength(30, MessageTemplate = "Length should not be greater than 30")]
        public string PANHolderName { get; set; }

        ////[EntlibRequired]
        public string BankName { get; set; }

        public int? AddressID { get; set; }

        ////[EntlibRequired]
        //[EntlibIntegerLength(11, MessageTemplate = "Invalid mobile number")]
        public string BankAccNo { get; set; }

        ////[EntlibRequired]
        //[EntlibStringLength(10, MessageTemplate = "Length should not be greater than 10")]
        public string IFSCCode { get; set; }

        ////[EntlibRequired]
        //[EntlibStringLength(50, MessageTemplate = "Length should not be greater than 50")]
        public string PayeeName { get; set; }

        //////[EntlibRequired]
        public string CheckLeafAttachedPath { get; set; }

        public string UserName { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public bool? IsValid { get; set; }

        public IEnumerable<MasDTO> LstAllBank { get; set; }

        public virtual Providers TblProvider { get; set; }

        public string FileIndex { get; set; }

        public string DMSReferenceNumber { get; set; }

        public string BankAccoutType { get; set; }
        public string PancardFile { get; set; }
        public string PancardFileName { get; set; }
    }

    public class ProviderDetails
    {
        ////[EntlibRequired]

        public string Ins_ContactPersonName { get; set; }

        ////[EntlibRequired]

        public string Ins_ContactPersonDesignation { get; set; }

        ////[EntlibRequired]

        public string Ins_LandLineNo { get; set; }

        ////[EntlibRequired]

        public string Ins_FaxNumber { get; set; }

        public string Ins_MobileNo { get; set; }

        ////[EntlibRequired]

        public string Ins_CommEmailID { get; set; }

        ////[EntlibRequired]

        public string Ins_CashlessEmailID { get; set; }

        ////[EntlibRequired]

        public string CMO_Name { get; set; }

        ////[EntlibRequired]

        public string CMO_Qualification { get; set; }

        ////[EntlibRequired]

        public string MedSup_Name { get; set; }

        ////[EntlibRequired]

        public string MedSup_Qualification { get; set; }

        ////[EntlibRequired]
        public string OwnerShip_Nature { get; set; }
        public string PrivateNature { get; set; }
        public string PrivateOwnershipFile { get; set; }
        public string PrivateOwnershipFileName { get; set; }

        ////[EntlibRequired]

        public string OwnerShip_Name { get; set; }

        ////[EntlibRequired]

        public string OwnerShip_Designation { get; set; }

        ////[EntlibRequired]

        public string OwnerShip_Qualification { get; set; }

        ////[EntlibRequired]

        public string AdminstrativeHead_Name { get; set; }

        ////[EntlibRequired]

        public string AdminstrativeHead_Designation { get; set; }

        ////[EntlibRequired]

        public string AdminstrativeHead_Qualification { get; set; }

        ////[EntlibRequired]

        public string AdminstrativeHead_EmailId { get; set; }

        ////[EntlibRequired]

        public string AdminstrativeHead_ContactNo { get; set; }

        public string AdministrativeHead_FaxNo { get; set; }

        public int ProviderDetailsID { get; set; }
        public int ProviderID { get; set; }


        public string Signature { get; set; }


        public string Signature_ApplicationDate { get; set; }


        public string Signature_Name_Desigination { get; set; }


        public virtual Providers Providers { get; set; }
        public string UserName { get; set; }

        //public class ProviderDetails
        //{
        //    ////[EntlibRequired]

        //    public string Ins_ContactPersonName { get; set; }

        //    ////[EntlibRequired]

        //    public string Ins_ContactPersonDesignation { get; set; }

        //    ////[EntlibRequired]

        //    public string Ins_LandLineNo { get; set; }

        //    ////[EntlibRequired]

        //    public string Ins_FaxNumber { get; set; }

        //    public string Ins_MobileNo { get; set; }

        //    ////[EntlibRequired]

        //    public string Ins_CommEmailID { get; set; }

        //    ////[EntlibRequired]

        //    public string Ins_CashlessEmailID { get; set; }

        //    ////[EntlibRequired]

        //    public string CMO_Name { get; set; }

        //    ////[EntlibRequired]

        //    public string CMO_Qualification { get; set; }

        //    ////[EntlibRequired]

        //    public string MedSup_Name { get; set; }

        //    ////[EntlibRequired]

        //    public string MedSup_Qualification { get; set; }

        //    ////[EntlibRequired]
        //    public string OwnerShip_Nature { get; set; }
        //    public string PrivateNature { get; set; }
        //    public string PrivateOwnershipFile { get; set; }
        //    public string PrivateOwnershipFileName { get; set; }

        //    ////[EntlibRequired]

        //    public string OwnerShip_Name { get; set; }

        //    ////[EntlibRequired]

        //    public string OwnerShip_Designation { get; set; }

        //    ////[EntlibRequired]

        //    public string OwnerShip_Qualification { get; set; }

        //    ////[EntlibRequired]

        //    public string AdminstrativeHead_Name { get; set; }

        //    ////[EntlibRequired]

        //    public string AdminstrativeHead_Designation { get; set; }

        //    ////[EntlibRequired]

        //    public string AdminstrativeHead_Qualification { get; set; }

        //    ////[EntlibRequired]

        //    public string AdminstrativeHead_EmailId { get; set; }

        //    ////[EntlibRequired]

        //    public string AdminstrativeHead_ContactNo { get; set; }

        //    public string AdministrativeHead_FaxNo { get; set; }

        //    public int ProviderDetailsID { get; set; }
        //    public int ProviderID { get; set; }


        //    public string Signature { get; set; }


        //    public string Signature_ApplicationDate { get; set; }


        //    public string Signature_Name_Desigination { get; set; }


        //    public virtual Providers Providers { get; set; }
        //    public string UserName { get; set; }


        //}
        public class ProviderEmpHistory
        {
            public int ProviderEmpHistoryID { get; set; }
            public int ProviderID { get; set; }
            public int CompanyTypeID { get; set; }

            public string TPAId { get; set; }
            public string PrivateInsurerId { get; set; }
            public string GovtSchemeId { get; set; }

            ////[EntlibRequired]
            public string IsDepaneled_Blacklisted { get; set; }

            public string DepaneledDescription { get; set; }
            public string DeEmpaneledFile { get; set; }
            public string Deempanelledfilename { get; set; }
            public string DEempanelmentdatetime { get; set; }

            public DateTime? DepaneledDateTime { get; set; }

            public string UserName { get; set; }

            public bool? IsValid { get; set; }


        }
        public class ClaimsSearchModelParam
        {
            public string Status { get; set; }
            public string ProviderName { get; set; }
            public string ClaimNo { get; set; }
            public string ShortClaimNo { get; set; }
            public string UHID { get; set; }
            public string FirstName { get; set; }
            public string Org_Name { get; set; }
            public string PolicyNo { get; set; }
            public string CorporateName { get; set; }
            public string EmployeeId { get; set; }

            public string PatientName { get; set; }
            public decimal? CorporateID { get; set; }
            //added for claim search
            public Nullable<DateTime> DOAFrom { get; set; }
            public Nullable<DateTime> DOATo { get; set; }
            public Nullable<DateTime> DODFrom { get; set; }
            public Nullable<DateTime> DODTo { get; set; }

            public Nullable<DateTime> DOB { get; set; }

            public Nullable<DateTime> ClaimReceivedFrom { get; set; }
            public Nullable<DateTime> ClaimReceivedTo { get; set; }
            public string UserName { get; set; }
            public string RoleName { get; set; }
            public string IPDNumber { get; set; }
            public string WorkItemNo { get; set; }
        }
        public partial class ClaimsSearchModelParamL
        {
            public ClaimsSearchModelParamL()
            {
                SearchModelobj = new List<ClaimsSearchModelParam>();
            }
            public List<ClaimsSearchModelParam> SearchModelobj { get; set; }
        }



        public class ProviderInspection
        {
            public decimal ProviderInsepectionID { get; set; }
            public decimal ProviderID { get; set; }
            public decimal ProviderApplicationID { get; set; }
            public string ProviderRefNo { get; set; }
            public int? AuditTypeID { get; set; }

            ////[EntlibRequired]
            public bool? IsVerified { get; set; }

            ////[EntlibRequired]
            public string Remarks { get; set; }
            public string DocumentsAttached { get; set; }
            public int? CreatedDateTime { get; set; }
            public string UserName { get; set; }
            public int? IsValid { get; set; }

            public string FileIndex { get; set; }
            public string DMSReferenceNumber { get; set; }
        }

        public class ProviderIT
        {
            public decimal ProviderITID { get; set; }

            public decimal ProviderID { get; set; }

            ////[EntlibRequired]
            public bool? HospitalInfoMgtSystem { get; set; }

            public string HospitalInfoMgtSystemDescription { get; set; }

            ////[EntlibRequired]
            public bool? InternetConnectivity { get; set; }

            //////[EntlibRequired]
            public int? BillingSystemId { get; set; }

            //////[EntlibRequired]
            public string PatientMedicialRecordsId { get; set; }

            ////[EntlibRequired]
            public bool? CodingPracticeFollowed { get; set; }


            public int? CodingPracticeTypeId { get; set; }

            public string CodingPracticeOthersDetails { get; set; }


            public string NonMedicialRecordsId { get; set; }

            ////[EntlibRequired]
            public bool? ConnectOnline_TPA { get; set; }

            ////[EntlibRequired]
            public string ArchivingRecords { get; set; }

            public DateTime? CreatedDateTime { get; set; }

            public string UserName { get; set; }

            public bool? IsValid { get; set; }

            ////[EntlibRequired]
            public string BillingSystem { get; set; }

            ////[EntlibRequired]
            public string PatientMedicialRecords { get; set; }

            public bool Physical { get; set; }
            public bool Digitalized { get; set; }
            public bool Computerized { get; set; }
            public bool Manual { get; set; }

            ////[EntlibRequired]
            public string NonMedicialRecords { get; set; }

            public string CodingPracticeType { get; set; }

            public Providers Providers { get; set; }



            //Properties for Generating Template of provider
            public string InternetConnectivityValue { get; set; }
            public string HospitalInfoMgtSystemValue { get; set; }
            public string CodingPracticeFollowedValue { get; set; }
            public string ConnectOnline_TPAValue { get; set; }
        }



    }

    public class ProviderMOU
    {
        public decimal ProviderMOUID { get; set; }
        public decimal ProviderID { get; set; }
        // ////[EntlibRequired]
        public DateTime? MOU_EffectiveFrom { get; set; }
        // ////[EntlibRequired]
        public DateTime? MOU_EffectiveTo { get; set; }
        // ////[EntlibRequired]
        public string MOU_Version { get; set; }
        // ////[EntlibRequired]
        public Nullable<int> MOU_ComplianceID { get; set; }
        public string MOU_InsCompID { get; set; }
        public string UplodedMOUFile { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public bool IsMOUFileChanges { get; set; }

        public bool MOU_InsComp { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public string Effective { get; set; }

        public bool NIC { get; set; }
        public bool OIC { get; set; }
        public bool NIA { get; set; }
        public bool UIIC { get; set; }

        public DateTime? RenewalMOU_EffectiveTo { get; set; }

        public string FilePath { get; set; }
        public string DMSReferenceNumber { get; set; }
        public string FinalSOCTariffFile { get; set; }
        public string FinalSOCTariffFileName { get; set; }

        public List<ProviderMOURemarks> LstProviderMOURemarks { get; set; }
    }
    public class ProviderMOUL
    {
        public ProviderMOUL()
        {
            MOU = new List<ProviderMOU>();
        }
        public List<ProviderMOU> MOU { get; set; }
    }
    public class ProviderMOURemarks
    {
        public string PageNo { get; set; }
        public string Remarks { get; set; }
    }

    public class ProviderPPNExculdeLevels
    {
        public decimal ProviderPPNExculdeLevelsID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<long> LeveloneID { get; set; }
        public string LevelOneIDSum { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }
    }

    public class ProviderPPNRate
    {
        public ProviderPPNRate()
        {
            LstProviderPPNRateDetail = new List<ProviderPPNRateDetail>();
        }
        public long PPNRateID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<decimal> CategoryID { get; set; }
        public Nullable<decimal> AilmentID { get; set; }
        public string SpecialCondition { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string CategoryNumber { get; set; }
        public string Exclusion { get; set; }
        public string Inclusion { get; set; }
        public Nullable<decimal> SOCConfigVersionID { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }

        public List<ProviderPPNRateDetail> LstProviderPPNRateDetail { get; set; }
    }

    public class ProviderPPNRateDetail
    {
        public long PPNRateDetailID { get; set; }
        public Nullable<long> PPNRateID { get; set; }
        public Nullable<int> Rate { get; set; }
        public string RoomType { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public List<string> DynamicRateColumn { get; set; }

    }

    public class ProviderRegDetails
    {
        public int ProviderRegDetailsID { get; set; }
        public int ProviderID { get; set; }

        ////[EntlibRequired]
        //[EntlibIntegerLength(20, MessageTemplate = "LandLine Number should not exceed 20 digits")]
        public string RegistrationNo { get; set; }

        ////[EntlibRequired]
        public DateTime? RegistrationDate { get; set; }
        public string StrRegistrationDate { get; set; }
        public string Strvalidupto { get; set; }

        public string RegistrationFileName { get; set; }
        public string RegistrationIndexNumber { get; set; }
        public DateTime? EstablishmentRegistrationdate { get; set; }
        public DateTime? EmpReqReceivedDate { get; set; }



        ////[EntlibRequired]
        public DateTime? ValidUpto { get; set; }

        ////[EntlibRequired]
        //[EntlibStringLength(50, MessageTemplate = "Hospital Registered Authority should not exceed 50 digits")]
        public string HospitalRegisteredAuthority { get; set; }
        public string ProviderRegistrationCertificate { get; set; }
        public string ClinicalEstablishmentAct { get; set; }

        //  ////[EntlibRequired]
        public string ComplianceWithStatutoryBodies { get; set; }
        public string ComplianceFile { get; set; }
        public string ComplianceFileName { get; set; }
        public string UserName { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public bool IsValid { get; set; }
    }

    public class ProviderSectionD
    {
        public ProviderSectionD()
        {
            AllControl = new List<AllControl>();
        }
        public int ProviderSectionDID { get; set; }
        public int ProviderID { get; set; }
        public ProviderOthers ProviderOthers { get; set; }

        public string HospTotalArea { get; set; }

        public string HospFloorArea { get; set; }

        public string IPD_Area { get; set; }

        public string OPD_Area { get; set; }

        public string OPD_Consult_Room { get; set; }

        public string OPD_Timing { get; set; }

        public string Hosp_noBeds { get; set; }
        public string Beds_noGeneral { get; set; }
        public string Beds_noDayCare { get; set; }
        public string Beds_noICU { get; set; }
        public string Beds_noCCU { get; set; }

        public string Rm_Wards { get; set; }
        public string Rm_TripleSharing { get; set; }
        public string Rm_TwinSharing { get; set; }
        public string Rm_Single { get; set; }
        public string Rm_DeluxeSuite { get; set; }

        public string Rm_Wards_rooms { get; set; }
        public string Rm_TwinSharing_rooms { get; set; }
        public string Rm_Single_rooms { get; set; }
        public string Rm_DeluxeSuite_rooms { get; set; }
        public string Rm_TripleSharing_rooms { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        // For Inspection
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }



        public List<AllControl> AllControl { get; set; }

        public string NoOfMinorOTs { get; set; }
        public string CathLabFacility { get; set; }
        public string LabourRooms { get; set; }
    }
    public class ProviderSectionI
    {
        public ProviderSectionI()
        {
            AllControl = new List<AllControl>();
        }

        public int ProviderID { get; set; }

        public string SelfDeclaration1 { get; set; }
        public string SelfDeclaration2 { get; set; }
        public string SelfDeclaration3 { get; set; }
        public string SelfDeclaration4 { get; set; }
        public string SelfDeclaration5 { get; set; }
        public string SelfDeclaration6 { get; set; }
        public string SelfDeclaration7 { get; set; }
        public string SelfDeclaration8 { get; set; }
        public string SelfDeclaration9 { get; set; }
        public string SelfDeclaration10 { get; set; }

        // For Inspection
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }

        public List<AllControl> AllControl { get; set; }

        // Changes as per new requirement
        public string SelfDeclaration9IfYes { get; set; }
        public string SelfDeclaration9Attachment { get; set; }
        public string SelfDeclaration8Attachment { get; set; }

    }

    public class ProviderOther
    {
        public decimal ProviderOtherID { get; set; }
        public decimal ProviderID { get; set; }
        public decimal ControlID { get; set; }
        public string Value1 { get; set; }
        public string Value2 { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
    }

    public class ProviderSectionG
    {
        public ProviderSectionG()
        {
            AllControl = new List<AllControl>();
        }
        public int ProviderID { get; set; }
        public string NumberOfPatients { get; set; }
        //public System.Web.HttpPostedFileBase NumberOfSurgerice { get; set; }
        //public System.Web.HttpPostedFileBase BedOccupancy { get; set; }
        public string BedOccupancy { get; set; }
        public string NumberOfSurgerice { get; set; }
        public string TurnOvRatioer { get; set; }
        public string AvgNoOfOPDPatients { get; set; }
        public string AvgLenOfStay { get; set; }
        public string NetDeathRate { get; set; }
        public string NeonatalMortalityRt { get; set; }
        public string MaternalMortalityRt { get; set; }
        public string CaesareanRt { get; set; }
        public string MedicationErrors { get; set; }
        public string TransfusionReaction { get; set; }
        public string CatheterRelUninaryTractInf { get; set; }
        public string Readmission { get; set; }
        public string Re_explorationRate { get; set; }
        public string PatientFalls { get; set; }
        public string Pressureulcers { get; set; }
        public string NeedLestickInjury { get; set; }
        public string MedOrCri_NoOfCases { get; set; }
        public string Pending { get; set; }
        public string Judgement { get; set; }

        // For Inspection
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }
        public List<AllControl> AllControl { get; set; }


        public string ListrequiredasperSectionGSlNo149 { get; set; }

    }

    public class ProviderSectionE
    {
        public ProviderSectionE()
        {
            AllControl = new List<AllControl>();
        }

        public int ProviderID { get; set; }

        public string LevelofCareprovided { get; set; }
        public string NoOfFullTimeDoctors { get; set; }
        public string DetailsOfFullTimeDoctors { get; set; }
        public string NoOfVisitingConsulting { get; set; }
        public string DetailsOfVisitingConsultants { get; set; }

        public string NoOfQualifiedNurses { get; set; }
        public string NoOfQualifiedTechnicians { get; set; }
        public string NoOfQualifiedParaMedicalStaffs { get; set; }
        public string Numberofadministrativestaffs { get; set; }
        // public string TotalNoOfQualifiedNonMedicalStaffs { get; set; }
        public string NoOf24HourRMO { get; set; }

        public string Qualificationof24hourRMO { get; set; }
        public string DoctorNurseratio { get; set; }
        public string Nursepatientratioforgeneralbeds { get; set; }
        public string Nursepatientratioforemergency { get; set; }
        public string NursepatientratioICU { get; set; }
        //ramesh Start
        public string IsRMOavailableroundtheclock { get; set; }
        public string IsQualifiedNurseavailableroundtheclock { get; set; }
        public string MaintainsDailyrecordsofpatientandmadeaccessibletoInsurancecompanies { get; set; }
        //RameshEnd
        public string GeneralMedicine { get; set; }
        public string GeneralSurgery { get; set; }
        public string Anesthesia { get; set; }
        public string InternalMedicine { get; set; }
        public string Cardiology { get; set; }

        public string Nephrology { get; set; }
        public string Neurology { get; set; }
        public string Pediatrics { get; set; }
        public string Pulmonology { get; set; }
        public string GastroEnterology { get; set; }

        public string Orthopedics { get; set; }
        public string Gynecology { get; set; }
        public string Obstetrics { get; set; }
        public string Oncology { get; set; }
        public string Urology { get; set; }

        public string Psychiatry { get; set; }
        public string ENT { get; set; }
        public string Neurosurgery { get; set; }
        public string Plasticsurgery { get; set; }
        public string Dermatology { get; set; }
        public string Ophthalmology { get; set; }
        public string PreventiveHealthcareCheckup { get; set; }

        public string Other { get; set; }

        public string EmergencyRoom { get; set; }
        public string IfYesEmergencyRoom { get; set; }

        public string MinorOT { get; set; }
        public string IfYesMinorOT { get; set; }

        public string ListofEquipmentAvailableinEmergencyRoom { get; set; }

        public string Ambulance { get; set; }

        public string AmbulanceAirLiftingFacility { get; set; }

        public string BurnsUnit { get; set; }
        public string TraumaCentre { get; set; }
        public string CasualtyServiceMaintainedBy { get; set; }


        public string OTFullyequipped { get; set; }


        //public string NoOfMajorOTs { get; set; }
        public string NoOfICUs { get; set; }

        public string NoOfMinorOTs { get; set; }
        public string CathLabFacility { get; set; }

        public string ListofEquipmentandFacilitiesinOT { get; set; }
        public string ListofEquipmentAvailableinICU { get; set; }
        public string ListofEquipmentAvailableinLaborRoom { get; set; }
        public string AnyOtherfacility { get; set; }
        public string Laboratoryservices { get; set; }
        public string Radiologyservices { get; set; }

        public string BloodBank { get; set; }
        public string FacilityforTreatingHIVAorIDSPatients { get; set; }
        public string Physiotherapy { get; set; }
        public string CounsellingService { get; set; }
        public string RehabilitationService { get; set; }
        public string MortuaryFacility { get; set; }
        public string PharmacyDayorNight { get; set; }

        //Header 5

        public string WasteDisposalSystem { get; set; }
        public string CSSD { get; set; }
        public string KitchenService { get; set; }
        public string WaterPurificationandFiltration { get; set; }
        public string Centralgassupply { get; set; }
        public string PowerBackup { get; set; }
        public string Parkingcapacity { get; set; }

        public string FourWheeler { get; set; }
        public string TwoWheeler { get; set; }

        public string ReceptionArea { get; set; }
        public string IfYesReceptionArea { get; set; }

        public string HousekeepingandLaundryservices { get; set; }
        public string GasPlantorBoilerorSterilizers { get; set; }
        public string WhetherfullyAirconditioned { get; set; }
        public string FireProtectionsystem { get; set; }
        public string WhetherEducationalcoursesoffered { get; set; }

        public string IfYesWhetherEducationalcoursesoffered { get; set; }

        public string InfectionControlCommittee { get; set; }
        public string LiftProvision { get; set; }
        public string RampFacility { get; set; }
        public string BioMedicalWasteDisposalSystem { get; set; }


        // For Inspection
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }

        public List<AllControl> AllControl { get; set; }

        // Columns Added in Screen level,As per new requirement.

        public string LabourRooms { get; set; }
        public string LaboratoryservicesownedBiochemistry { get; set; }
        public string LaboratoryservicesownedPathology { get; set; }
        public string LaboratoryservicesownedMicrobiology { get; set; }
        public string LaboratoryservicesownedHaematology { get; set; }
        public string LaboratoryservicesownedSerologyOrImmunology { get; set; }
        public string LaboratoryservicesownedHistopathology { get; set; }
        public string LaboratoryservicesownedEndocrinology { get; set; }
        public string RadiologyservicesownedXRay { get; set; }
        public string RadiologyservicesownedECG { get; set; }
        public string RadiologyservicesownedUSG { get; set; }
        public string RadiologyservicesownedPortableUSG { get; set; }
        public string RadiologyservicesownedPortableXray { get; set; }
        public string RadiologyservicesownedEchoBoneDensitometer { get; set; }
        public string RadiologyservicesownedColourDoppler { get; set; }
        public string RadiologyservicesownedMammograph { get; set; }
        public string RadiologyservicesownedCTScan { get; set; }
        public string RadiologyservicesownedMRI { get; set; }
        public string RadiologyservicesownedPETScan { get; set; }

        //for upload control
        public string CopyoflicenceforrunningBloodBankwhereverapplicable { get; set; }
        public string CopyofFireDepartmentclearancecertificate { get; set; }



    }
    public class ProviderSectionH
    {
        public ProviderSectionH()
        {
            AllControl = new List<AllControl>();
        }


        public int ProviderID { get; set; }
        public int EmpanelmentSectionID { get; set; }
        public string ProviderRegistrationCertificate { get; set; }
        public string PhotographsofProvider { get; set; }
        public string CopyofPANCard { get; set; }
        public string CopyOfPollutionControlBoard { get; set; }
        public string CopyofcancelledCheque { get; set; }

        public string ClinicalEstablishmentAct { get; set; }
        public string CopyoflicenseforrunningBloodBank { get; set; }
        public string CopyOfLenienceforPharmacyRegistrationDetails { get; set; }
        public string CopyofNABHorJCIorISO { get; set; }
        public string CopyofFireDepartmentclearancecertificate { get; set; }

        public string CopyofProviderTariff { get; set; }
        public string ListrequiredasperSectionESlNo55b { get; set; }
        public string ListrequiredasperSectionESlNo56b { get; set; }
        public string ListrequiredasperSectionESlNo86 { get; set; }
        public string ListrequiredasperSectionESlNo96a { get; set; }

        public string ListrequiredasperSectionESlNo96b { get; set; }
        public string ListrequiredasperSectionESlNo96c { get; set; }
        public string ListrequiredasperSectionESlNo97 { get; set; }
        public string ListrequiredasperSectionESlNo98 { get; set; }
        public string ListrequiredasperSectionESlNo99 { get; set; }

        public string ListrequiredasperSectionGSlNo130 { get; set; }
        public string ListrequiredasperSectionGSlNo132 { get; set; }
        public string ListrequiredasperSectionGSlNo149 { get; set; }
        public string OtherAnnexure { get; set; }

        public string ProviderSOCAndTariff { get; set; }
        public string ProviderTaxAndExemptionCertificate { get; set; }

        // For Inspection
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }
        public DateTime? CreatedDateTime { get; set; }

        public List<AllControl> AllControl { get; set; }
    }

    public class ProviderSOC
    {
        public decimal ProviderSOCID { get; set; }
        public decimal ProviderID { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public string Version { get; set; }
        public string InitiatedBy { get; set; }
        public int? TypeID { get; set; }
        public string Name { get; set; }
        public string ProviderStatus { get; set; }
        public string TPAStatus { get; set; }
        public string Status { get; set; }
        public DateTime? StatusDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public bool IsValid { get; set; }

        public ProviderSOCDiscount ProviderSOCDiscount { get; set; }
    }

    public class ProviderSOCDiscount
    {
        public decimal ProviderSOC_DiscountID { get; set; }
        public decimal ProviderID { get; set; }
        public decimal ProviderSOCID { get; set; }
        public int? SOCDiscountTypeID { get; set; }
        public string Code { get; set; }
        public string Discount { get; set; }
        public string RangeType { get; set; }
        public string MinVal { get; set; }
        public string MaxVal { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public bool? IsValid { get; set; }
    }

    public class ProviderWelcomeKit
    {
        public decimal ProviderKitID { get; set; }
        public decimal ProviderID { get; set; }

        ////[EntlibRequired]
        public DateTime? KitGenerationDateTime { get; set; }
        public string kittime { get; set; }
        public Nullable<decimal> DispatchID { get; set; }
        public string UserName { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public DispatchDetails DispatchDetails { get; set; }
    }
    public class SectionA
    {
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }
    }

    public class SectionB
    {
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }
    }

    public class SectionC
    {
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }
    }

    public class SectionF
    {
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }
    }

    public class SectionJ
    {
        public Nullable<bool> IsVerified { get; set; }
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public string FileIndex { get; set; }
    }


    //grading
    public class GradingStructure
    {
        public GradingStructure()
        {
            this.tblProviderGradeScores = new HashSet<ProviderGradeScore>();
            providergrading = new ProviderGrading();
            ProviderGradingDetail = new ProviderGradingDetail();
        }

        public decimal GradeStructureID { get; set; }
        public int GradeLevel { get; set; }
        public string CategoryName { get; set; }
        public Nullable<int> ParentID { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string ParameterName { get; set; }
        public virtual ICollection<ProviderGradeScore> tblProviderGradeScores { get; set; }
        public ProviderGrading providergrading { get; set; }
        public ProviderGradingDetail ProviderGradingDetail { get; set; }
        public List<ProviderVersion> ListProviderVersion { get; set; }

    }
    public class ProviderGradeScore
    {
        public decimal GradeScoreID { get; set; }
        public decimal GradeStructureID { get; set; }
        public Nullable<int> ScoreTypeID { get; set; }
        public string Value1 { get; set; }
        public string Value2 { get; set; }
        public decimal Score { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual MstCommonType tblMstCommonType { get; set; }
        public virtual GradingStructure objProviderGradeStructure { get; set; }
    }

    public class GradingParameterStructure
    {
        public GradingParameterStructure()
        {
            this.tblProviderGradingParameters = new List<ProviderGradingParameter>();
        }
        public int SNO { get; set; }
        public int ParameterID { get; set; }
        public string ParameterName { get; set; }
        public string ParameterType { get; set; }
        public string TableName { get; set; }
        public Nullable<int> RowId { get; set; }

        public string CategoryName { get; set; }
        public decimal GradingParameterID { get; set; }

        public virtual IList<ProviderGradingParameter> tblProviderGradingParameters { get; set; }

    }
    public class ProviderGradingParameter
    {


        public ProviderGradingParameter()
        {
            this.tblProviderGradingRanges = new HashSet<ProviderGradingRange>();
        }

        public decimal GradingParameterID { get; set; }
        public Nullable<decimal> GradingCategoryID { get; set; }
        public int ParameterID { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }



        public virtual GradingParameterStructure tblMstGradingParameterStructure { get; set; }
        public virtual ProviderGradingCategory tblProviderGradingCategory { get; set; }
        public virtual ICollection<ProviderGradingRange> tblProviderGradingRanges { get; set; }


    }
    public class ProviderGradingParameterL
    {
        public ProviderGradingParameterL()
        {
            GradingP = new List<ProviderGradingParameter>();
        }
        public List<ProviderGradingParameter> GradingP { get; set; }
    }
    public class ProviderGradingCategory
    {
        //public ProviderGradingCategory()
        //{
        //    this.tblProviderGradingParameters = new HashSet<ProviderGradingParameter>();
        //}

        public decimal GradingCategoryID { get; set; }
        public string CategoryName { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        //public virtual ICollection<ProviderGradingParameter> tblProviderGradingParameters { get; set; }
    }
    public class ProviderGradingCategoryL
    {
        public ProviderGradingCategoryL()
        {
            GradingCategory = new List<ProviderGradingCategory>();
        }
        public List<ProviderGradingCategory> GradingCategory { get; set; }

    }
    public class ProviderGradingRange
    {
        public decimal GradingRangeID { get; set; }
        public Nullable<decimal> GradingParameterID { get; set; }
        public string Value { get; set; }
        public int? FromValue { get; set; }
        public int? ToValue { get; set; }
        public decimal? Score { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual ProviderGradingParameter tblProviderGradingParameter { get; set; }
    }
    public class ProviderGrade
    {
        //public ProviderGrade();

        public DateTime? CreatedDateTime { get; set; }
        public decimal? FromValue { get; set; }
        public string Grade { get; set; }
        public decimal GradeID { get; set; }
        public bool? IsValid { get; set; }
        public decimal? ToValue { get; set; }
        public string UserName { get; set; }
    }
    public class ProviderVersion
    {
        public ProviderVersion()
        {
            this.tblProviderScorings = new List<ProviderScoring>();
            this.tblProviderScoringDetails = new List<ProviderScoringDetail>();
        }

        public decimal ProviderVersionID { get; set; }
        public string VersionNumber { get; set; }
        public Nullable<System.DateTime> EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public string Remarks { get; set; }
        public Nullable<decimal> TotalScore { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public int SrNo { get; set; }
        public string EffFromString { get; set; }
        public string EffToString { get; set; }
        public virtual List<ProviderScoring> tblProviderScorings { get; set; }
        public virtual List<ProviderScoringDetail> tblProviderScoringDetails { get; set; }
        public IEnumerable<MasDTO> LoadProviderFacilities { get; set; }
        public IEnumerable<MasDTO> LoadProviderSubFacilities { get; set; }
    }
    public partial class ProviderScoring
    {
        public ProviderScoring()
        {
            this.tblProviderScoringDetails = new List<ProviderScoringDetail>();
        }

        public decimal ProviderScoringID { get; set; }
        public Nullable<decimal> ProviderVersionID { get; set; }
        public Nullable<int> ProviderFacilityID { get; set; }
        public Nullable<int> ProviderSubFacilityID { get; set; }
        public Nullable<int> ScoringFactorID { get; set; }
        public Nullable<decimal> NetScore { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string FacilityName { get; set; }
        public string SubFacilityName { get; set; }
        public string EffectiveFrom { get; set; }
        public string EffectiveTo { get; set; }
        public string VersionNo { get; set; }
        public string RemainCount { get; set; }
        public string FactorValue { get; set; }
        public Nullable<decimal> FlatScore { get; set; }
        public decimal SRCount { get; set; }




        public IEnumerable<MasDTO> LoadProviderFacilities { get; set; }
        public IEnumerable<MasDTO> LoadProviderSubFacilities { get; set; }

        public virtual MstCommonType tblMstCommonType { get; set; }
        public virtual MstProviderFacility tblMstProviderFacility { get; set; }
        public virtual MstProviderSubFacility tblMstProviderSubFacility { get; set; }
        public virtual ProviderVersion tblProviderVersion { get; set; }
        public virtual List<ProviderScoringDetail> tblProviderScoringDetails { get; set; }
    }

    public partial class ProviderScoringDetail
    {
        public decimal ProviderScoringDetailID { get; set; }
        public Nullable<decimal> ProviderScoringID { get; set; }
        public string StartValue { get; set; }
        public string EndValue { get; set; }
        public Nullable<decimal> Score { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<int> ProviderFacilityID { get; set; }
        public Nullable<int> ProviderSubFacilityID { get; set; }
        public Nullable<int> ScoringFactorID { get; set; }
        public Nullable<decimal> NetScore { get; set; }

        public virtual ProviderScoring tblProviderScoring { get; set; }
    }

    public partial class MstProviderFacility
    {
        public MstProviderFacility()
        {
            this.tblMstProviderSubFacilities = new HashSet<MstProviderSubFacility>();
            this.tblProviderScorings = new HashSet<ProviderScoring>();
        }

        public int ProviderFacilityID { get; set; }
        public string FacilityName { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<int> Factor { get; set; }

        public virtual ICollection<MstProviderSubFacility> tblMstProviderSubFacilities { get; set; }
        public virtual ICollection<ProviderScoring> tblProviderScorings { get; set; }
        public virtual MstCommonType tblMstCommonType { get; set; }
    }

    public partial class MstProviderSubFacility
    {
        public MstProviderSubFacility()
        {
            this.tblProviderScorings = new HashSet<ProviderScoring>();
        }

        public int ProviderSubFacilityID { get; set; }
        public Nullable<int> ProviderFacilityID { get; set; }
        public string FacilityName { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual MstProviderFacility tblMstProviderFacility { get; set; }
        public virtual ICollection<ProviderScoring> tblProviderScorings { get; set; }
    }

    //public partial class  ProviderCategory
    //{
    //    public ProviderCategory()
    //    {
    //        this.tblProviders = new HashSet<Provider>();

    //        this.tblProviderSubCategories = new HashSet<ProviderSubCategory>();
    //    }

    //    public decimal ProviderCategoryID { get; set; }
    //    public Nullable<decimal> ProviderTypeID { get; set; }
    //    public string Category { get; set; }
    //    public System.DateTime EffectiveFrom { get; set; }
    //    public Nullable<System.DateTime> EffectiveTo { get; set; }
    //    public string Status { get; set; }
    //    public string UserName { get; set; }
    //    public Nullable<System.DateTime> CreatedDateTime { get; set; }
    //    public Nullable<bool> IsValid { get; set; }

    //    public virtual ICollection<tblProvider> tblProviders { get; set; }

    //    public virtual ICollection<tblProviderSubCategory> tblProviderSubCategories { get; set; }
    //    public virtual tblProviderType tblProviderType { get; set; }
    //}
    public partial class ProviderGrading
    {
        public ProviderGrading()
        {
            this.tblProviderGradingDetails = new List<ProviderGradingDetail>();
        }

        public decimal ProviderGradingID { get; set; }
        public Nullable<int> ProviderCategoryID { get; set; }
        public string VersionNumber { get; set; }
        public string ScoringVersionNumber { get; set; }
        public Nullable<System.DateTime> EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string Status { get; set; }
        public string ProductCategory { get; set; }
        public string StatusOfFields { get; set; }
        public string EffectiveFromString { get; set; }
        public string EffectiveToString { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }
        public int ProviderTypeID { get; set; }
        public int TotalScore { get; set; }
        public int ScoringMinScore { get; set; }



        public IEnumerable<MasDTO> LoadProviderCategory { get; set; }


        public virtual MstProviderCategory tblMstProviderCategory { get; set; }
        public virtual List<ProviderGradingDetail> tblProviderGradingDetails { get; set; }
    }

    public partial class ProviderGradingDetail
    {
        public decimal ProviderGradingDetailsID { get; set; }
        public Nullable<decimal> ProviderGradingID { get; set; }
        public Nullable<int> StartScore { get; set; }
        public Nullable<int> EndScore { get; set; }
        public string Grade { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string Status { get; set; }


        public virtual ProviderGrading tblProviderGrading { get; set; }
    }
    public partial class MstProviderCategory
    {
        public MstProviderCategory()
        {
            this.tblMstProviderSubCategories = new List<MstProviderSubCategory>();
            this.tblProviderGradings = new List<ProviderGrading>();
        }

        public int ProviderCategoryID { get; set; }
        public int ProviderTypeID { get; set; }
        public string ProviderCategoryName { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual MstCommonType tblMstCommonType { get; set; }
        public virtual List<MstProviderSubCategory> tblMstProviderSubCategories { get; set; }
        public virtual List<ProviderGrading> tblProviderGradings { get; set; }

        public IEnumerable<MasDTO> LoadProviderCategory { get; set; }

    }
    public partial class MstProviderSubCategory
    {
        public int ProviderSubCategoryID { get; set; }
        public int ProviderCategoryID { get; set; }
        public string ProviderSubCategoryName { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual MstProviderCategory tblMstProviderCategory { get; set; }
    }

    //renewal
    public class ProviderConfiguration
    {

        public string ProviderTypeName { get; set; }
        public string EffectiveDate { get; set; }
        public string Status { get; set; }
        public string Category { get; set; }
        public string SubCategoy { get; set; }

        public string LevelNo { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> ParentID { get; set; }
        public string UserName { get; set; }

        public Nullable<bool> IsValid { get; set; }
        public Nullable<decimal> TPAAmount { get; set; }
        public decimal NegotiatedTariff { get; set; }
        public decimal ProviderID { get; set; }
        public string SNO { get; set; }

    }
    public class ProviderType
    {
        public ProviderType()
        {
            this.ProviderCategories = new HashSet<ProviderCategory>();
        }
        public decimal ProviderTypeID { get; set; }
        public Nullable<int> ZonelID { get; set; }
        public string ProviderTypeName { get; set; }
        public System.DateTime EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTO { get; set; }
        public string Status { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public string AddOrModify { get; set; }
        public virtual MStZonal MStZonal { get; set; }
        public virtual ICollection<ProviderCategory> ProviderCategories { get; set; }
        public List<MasDTO> ConfiguredProviderTypes { get; set; }
    }
    public class MStZonal
    {
        public MStZonal()
        {
            this.ProviderTypes = new HashSet<ProviderType>();
        }

        public int ZonalID { get; set; }
        public string ZonalName { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }

        public virtual ICollection<ProviderType> ProviderTypes { get; set; }
    }
    public partial class ProviderCategory
    {
        public ProviderCategory()
        {
            this.ProviderSubCategories = new HashSet<ProviderSubCategory>();
        }

        public decimal ProviderCategoryID { get; set; }
        public Nullable<decimal> ProviderTypeID { get; set; }
        public string Category { get; set; }

        public System.DateTime EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public string Status { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string ProviderTypeName { get; set; }

        public virtual ICollection<ProviderSubCategory> ProviderSubCategories { get; set; }
    }
    public partial class ProviderSubCategory
    {
        public string ProviderTypeName { get; set; }
        public string Category { get; set; }

        public decimal ProviderSubCategoryID { get; set; }
        public Nullable<decimal> ProviderCategoryID { get; set; }
        public string SubCategory { get; set; }
        public System.DateTime EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public string Status { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual ProviderCategory ProviderCategory { get; set; }
    }
    public class ProviderDashboardItems
    {
        public string Flag { get; set; }
        public string ClaimID { get; set; }
        public string InsCompName { get; set; }
        public string UHID { get; set; }
        public string ProviderName { get; set; }
        public string ClaimStatus { get; set; }
        public string ReqAmount { get; set; }
        public string DateOfReq { get; set; }




    }
    public class PPNCategory
    {
        public decimal PPNCategoryID { get; set; }
        public decimal? ProviderSOCConfigID { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public DateTime? CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public bool? IsValid { get; set; }
        public IEnumerable<MasDTO> lstPPNMaster { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public decimal VersionId { get; set; }
        public int SNO { get; set; }

    }
    public class PPNCategoryAilment
    {
        public decimal? PPNCategoryAilmentDetail { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public decimal PPNCategoryAilmentID { get; set; }
        public decimal? PPNCategoryID { get; set; }
        public string ProcedureCode { get; set; }
        public string ProcedureName { get; set; }
        public int? LOS { get; set; }
        public DateTime CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public DateTime ModifiedDatetime { get; set; }
        public bool IsValid { get; set; }
        public string InclusionData { get; set; }
        public string ExclusionData { get; set; }
        public IEnumerable<MasDTO> objInclusion { get; set; }
        public IEnumerable<MasDTO> objExclusion { get; set; }
        public int SNO { get; set; }

    }




    public partial class ProviderSOCConfigForPPN
    {
        public string DisplayStatus { get; set; }
        public string StrEffectiveFrom { get; set; }
        public string StrEffectiveTo { get; set; }
        public decimal ProviderSOCConfigID { get; set; }
        public string VersionNumber { get; set; }
        public Nullable<System.DateTime> EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public Nullable<int> Type { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public decimal VersionId { get; set; }
        public int SNO { get; set; }
        public Nullable<decimal> IRDAMasterVersionID { get; set; }
        public string IRDAMasterVersionNo { get; set; }





    }

    public partial class PPNMstRoomType
    {
        public decimal PPNMstRoomTypesID { get; set; }
        public Nullable<long> LevelThreeID { get; set; }
        public Nullable<decimal> ProviderSOCConfigID { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string LevelThree { get; set; }
        public int SNO { get; set; }



        //public virtual tblMstSOCLevelThree tblMstSOCLevelThree { get; set; }
        //public virtual tblMstSOCLevelThree tblMstSOCLevelThree1 { get; set; }
        //public virtual tblProviderSOCConfig tblProviderSOCConfig { get; set; }
    }

    public partial class PPNLevel
    {


        public decimal PPNLevelID { get; set; }
        public Nullable<decimal> ProviderSOCConfigID { get; set; }
        public string LevelName { get; set; }
        public string LevelNo { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<long> LevelOneID { get; set; }
        public IEnumerable<MasDTO> objList { get; set; }
        public IEnumerable<MasDTO> objLevelDetail { get; set; }
        public string LevelThree { get; set; }
        public int SNO { get; set; }

        //public virtual ICollection<tblPPNCategoryAilmentDetail> tblPPNCategoryAilmentDetails { get; set; }

        //public virtual tblProviderSOCConfig tblProviderSOCConfig { get; set; }
    }

    public partial class PPNLevelDetail
    {
        public decimal PPNLevelDetailID { get; set; }
        public Nullable<decimal> PPNLevelID { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<long> LevelOneID { get; set; }
        public Nullable<long> LevelThreeID { get; set; }
        public int SNO { get; set; }


        //public virtual tblMstSOCLevelOne tblMstSOCLevelOne { get; set; }
        //public virtual tblPPNLevel tblPPNLevel { get; set; }
    }

    public class PPNLevelFiveData
    {
        public string L4HITPACode { get; set; }
        public string HospitalCode { get; set; }
        public string HospitalDescription { get; set; }
        public string Charges { get; set; }
        public int UnitORLOS { get; set; }
    }
    public class ProviderOthers
    {
        public ProviderOthers()
        {
            tblAllControl = new AllControl();
            displayNames = new List<Display>();
            descriptions = new List<Description>();
            WorkFlowTemp = new WorkFlowTemp();
        }

        public Guid Id { get; set; }
        public string Remarks { get; set; }
        public string StateName { get; set; }
        public string WorkflowName { get; set; }



        public decimal ProviderOtherID { get; set; }
        public decimal ProviderID { get; set; }
        public decimal ControlID { get; set; }
        public string Value1 { get; set; }
        public string Value2 { get; set; }
        public string DisplayName { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public List<Display> displayNames { get; set; }
        public virtual AllControl tblAllControl { get; set; }
        public IEnumerable<TariffStructure> Level1_Tariffs { get; set; }
        public string Level1Tariff { get; set; }

        public string Description { get; set; }
        public List<Description> descriptions { get; set; }
        public WorkFlowTemp WorkFlowTemp { get; set; }

    }
    public class Display
    {
        public string DisplayName { get; set; }
    }
    public class Description
    {
        public string Description1 { get; set; }
    }

    //public class SearchModel
    //{
    //    public SearchModel()
    //    {
    //        //_otherChargesGridItems = new List<otherChargesGridItems>();
    //        //_roomChargesGridItems = new List<roomChargesGridItems>();
    //        //_nursingChargesGridItems = new List<nursingChargesGridItems>();
    //        //_dutyDoctorChargesGridItems = new List<dutyDoctorChargesGridItems>();
    //        //_monitorChargesGridItems = new List<monitorChargesGridItems>();


    //    }
    //    public string ProviderName { get; set; }
    //    public string ProviderCode { get; set; }
    //    public decimal? ProviderID { get; set; }
    //    public int? StatusID { get; set; }
    //    public int StateID { get; set; }
    //    public string Address { get; set; }
    //    public int DistrictID { get; set; }
    //    public int CityID { get; set; }
    //    public Nullable<int> InsuranceCompanyId { get; set; }
    //    public string InsuranceCompanyName { get; set; }
    //    public string ID { get; set; }
    //    public string HospitalID { get; set; }
    //    public string IIBID { get; set; }
    //    public bool? Isnetwork { get; set; }
    //    public string CurrentProcessName { get; set; }
    //    public string NetworkType { get; set; }
    //    public string ProviderStatus { get; set; }
    //    public string ProviderRefNo { get; set; }
    //    public string InsuranceCompanyofMOU { get; set; }
    //    public string State { get; set; }
    //    public string City { get; set; }
    //    public string LstZoneID { get; set; }
    //    public bool? IsIndia { get; set; }
    //    public Nullable<int> ZoneID { get; set; }
    //    public IEnumerable<MasDTO> RoomTypes { get; set; }
    //    public Nullable<int> ControllID { get; set; }
    //    public Nullable<int> ProviderTypeID { get; set; }


    //    public IEnumerable<MasDTO> LstAllStates { get; set; }
    //    public IEnumerable<MasDTO> LstAllDistricts { get; set; }
    //    public IEnumerable<MasDTO> LstAllCities { get; set; }
    //    public IEnumerable<MasDTO> LstSpecialization { get; set; }
    //    public IEnumerable<MasDTO> LstProviderType { get; set; }


    //    public IEnumerable<MasDTO> LstAllPrtIns { get; set; }
    //    public List<roomChargesGridItems> _roomChargesGridItems { get; set; }
    //    public List<otherChargesGridItems> _otherChargesGridItems { get; set; }
    //    public List<nursingChargesGridItems> _nursingChargesGridItems { get; set; }
    //    public List<dutyDoctorChargesGridItems> _dutyDoctorChargesGridItems { get; set; }
    //    public List<monitorChargesGridItems> _monitorChargesGridItems { get; set; }


    //    public int? WorkFlowProcessID { get; set; }
    //    public string WorkFlowStatus { get; set; }
    //    public IEnumerable<MasDTO> LstWorkFlowProcess { get; set; }

    //    public string WorkItemNo { get; set; }

    //}


    //public class roomChargesGridItems
    //{
    //    public decimal TariffStructureID { get; set; }
    //    public string Description { get; set; }
    //    public string Remarks { get; set; }
    //    public Nullable<int> ParentID { get; set; }
    //}
    //public class otherChargesGridItems
    //{
    //    public decimal TariffStructureID { get; set; }
    //    public string Description { get; set; }
    //    public string Remarks { get; set; }
    //    public Nullable<int> ParentID { get; set; }
    //}
    //public class nursingChargesGridItems
    //{
    //    public decimal TariffStructureID { get; set; }
    //    public string Description { get; set; }
    //    public string Remarks { get; set; }
    //    public Nullable<int> ParentID { get; set; }
    //}
    //public class dutyDoctorChargesGridItems
    //{
    //    public decimal TariffStructureID { get; set; }
    //    public string Description { get; set; }
    //    public string Remarks { get; set; }
    //    public Nullable<int> ParentID { get; set; }
    //}
    //public class monitorChargesGridItems
    //{
    //    public decimal TariffStructureID { get; set; }
    //    public string Description { get; set; }
    //    public string Remarks { get; set; }
    //    public Nullable<int> ParentID { get; set; }
    //}

    public class TariffStructure
    {
        public TariffStructure()
        {
            WorkFlowTemp = new WorkFlowTemp();
        }
        public decimal TariffStructureID { get; set; }
        public string Code { get; set; }
        public string LevelNo { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> ParentID { get; set; }
        public string UserName { get; set; }
        //public Nullable<System.DateTime> CreatedDateTime { get; set; } 
        public Nullable<bool> IsValid { get; set; }
        public Nullable<decimal> TPAAmount { get; set; }
        public decimal NegotiatedTariff { get; set; }
        public decimal ProviderID { get; set; }
        public WorkFlowTemp WorkFlowTemp { get; set; }

    }
    //voluntary termination
    public class ProviderTermination
    {
        public decimal ProviderTerminationID { get; set; }
        public decimal ProviderID { get; set; }
        public string TerminationID { get; set; }
        public string ProviderRemarks { get; set; }
        public string ProviderFiles { get; set; }
        public string SupervisorRemarks { get; set; }
        public string SupervisorFiles { get; set; }
        public Nullable<bool> IsSOCModified { get; set; }
        public string UploadedFilesForVoluntary { get; set; }
        public Nullable<decimal> OrganizationID { get; set; }
        public string OrganizationRemarks { get; set; }
        public Nullable<decimal> DispatchID { get; set; }
        public string Status { get; set; }
        public Nullable<int> StatusID { get; set; }
        public Nullable<System.Guid> WorkFlowID { get; set; }
        public Nullable<System.Guid> UserID { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> EffectiveDate { get; set; }
        public string TerminationReason { get; set; }
        public string DMSReferenceNumber { get; set; }
        public string IndexNumber { get; set; }
        public string SupervisorDMSReferenceNumber { get; set; }
        public string SupervisorIndexNumber { get; set; }
        public string WorkItemNo { get; set; }
    }

    //normal issues
    public class ProviderGradeDetailsForGrid
    {
        public decimal ProviderGradingDetailsID { get; set; }
        public Nullable<int> StartScore { get; set; }
        public Nullable<int> EndScore { get; set; }
        public string Grade { get; set; }
        public string Status { get; set; }
        public int SrNo { get; set; }
        public int LastSrNo { get; set; }



    }

    public class ProviderGradingForGrid
    {
        public ProviderGradingForGrid()
        {

        }
        public string ScoringVersionNumber { get; set; }
        public decimal ProviderGradingID { get; set; }
        public string VersionNumber { get; set; }
        public Nullable<System.DateTime> EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public string Status { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string ProductCategory { get; set; }
        public int SrNo { get; set; }
        public string EffecFromString { get; set; }
        public string EffecToString { get; set; }
        public string ProviderType { get; set; }
        public int ProviderTypeID { get; set; }



    }

    //provider
    public class Providers
    {
        public Providers()
        {
            LstHospitalLevel5Model = new List<HospitalLevel5Model>();
            LstProviderRoomType = new List<ProviderRoomType>();
            LstProviderSOCConfig = new List<ProviderSOCConfig>();
            ListofTPAS = new List<OrgTPADetail>();

            SectionA = new SectionA();
            SectionB = new SectionB();
            SectionC = new SectionC();
            SectionF = new SectionF();
            SectionJ = new SectionJ();
            documents = new Documents();
            ProviderWorkFlowActivityLog = new ProviderWorkFlowActivityLog();
            dispatchDetails = new DispatchDetails();
            ProviderSectionDs = new ProviderSectionD();
            ProviderSectionHs = new ProviderSectionH();
            ProviderSectionEs = new ProviderSectionE();
            objProviderSectionI = new ProviderSectionI();
            objProviderSectionG = new ProviderSectionG();
            AllControl = new AllControl();
            objProviderAddress = new Address();
            providerDetails = new ProviderDetails();
            providerRegDetails = new ProviderRegDetails();
            providerAccreditationDetail = new ProviderAccreditationDetail();
            ProviderApplication = new ProviderApplication();
            CascadingDropdownModel = new CascadingDropdownModel();
            ProviderGrid = new List<ProviderGrid>();
            objProviderBank = new ProviderBank();
            //RegisterRequestModel = new RegisterRequestModel();
            //RegisterHistoryModel = new RegisterHistoryModel();
            //Remarksmodel = new List<Remarksmodel>();
            WorkFlowTemp = new WorkFlowTemp();
            ProviderMOU = new ProviderMOU();

            ProviderTerminationLst = new List<ProviderTerminationList>();
            ProviderTerminationModel = new ProviderTermination();

            nonNetworkHospitalDetails = new NonNetworkHospitalDetails();
            objProviderDeempanelment = new ProviderDeempanelment();
            this.tblProviderWorkFlowActivityLogs = new HashSet<ProviderWorkFlowActivityLog>();
            this.tblProviderDiscounts = new List<ProviderDiscount>();
            LstTDSVersion = new List<TDSVersion>();
            //objproviderTPABankDetails = new ProviderTPABankDetails();
            LstproviderTPAbankdetails = new List<ProviderTPABankDetails>();
        }
        public List<ProviderBank> LstProviderBank { get; set; }
        public List<TDSVersion> LstTDSVersion { get; set; }
        public List<OrgTPADetail> ListofTPAS { get; set; }
        //public ProviderTPABankDetails objproviderTPABankDetails { get; set; }
        public List<ProviderTPABankDetails> LstproviderTPAbankdetails { get; set; }
        //TODO: model data for Voluntary TerminationGrid
        public bool IsSOCEditable { get; set; }
        public string ReviseSOC { get; set; }
        public string VoluntaryModify { get; set; }
        public string TerminationId { get; set; }
        public string DateOfRequest { get; set; }

        public int id { get; set; }


        public string ProviderName { get; set; }

        // [Remote("IsRegistrationNoUnique", "Provider", ErrorMessage = "Provider already exists", HttpMethod = "POST")]
        public string RegistrationNo { get; set; }

        //[Remote("IsAdminstrativeHead_NameUnique", "Provider", ErrorMessage = "Provider already exists", HttpMethod = "POST")]
        public string AdminstrativeHead_Name { get; set; }

        //[Remote("IsAdminstrativeHead_EmailIdUnique", "Provider", ErrorMessage = "Provider already exists", HttpMethod = "POST")]
        public string AdminstrativeHead_EmailId { get; set; }

        // [Remote("IsAdminstrativeHead_ContactNoUnique", "Provider", ErrorMessage = "Provider already exists", HttpMethod = "POST")]
        public string AdminstrativeHead_ContactNo { get; set; }

        // [Remote("IsAdministrativeHead_FaxNoUnique", "Provider", ErrorMessage = "Provider already exists", HttpMethod = "POST")]
        public string AdministrativeHead_FaxNo { get; set; }

        public byte[] RowVersion { get; set; }
        public int ProviderID { get; set; }
        ////[EntlibRequired]
        public string Address { get; set; }
        ////[EntlibRequired]
        public bool PPN { get; set; }
        public string Landmark { get; set; }
        public string TownName { get; set; }
        //---------------------------------
        public string CreatedBy_Role { get; set; }
        public Nullable<bool> Portalsubmit { get; set; }
        public Nullable<bool> PortalRenewal { get; set; }
        public Nullable<int> StateID { get; set; }

        public Nullable<int> DistrictID { get; set; }

        public Nullable<int> CityID { get; set; }
        public Nullable<System.DateTime> ModifiedDateTime { get; set; }
        public Nullable<int> CountryID { get; set; }
        public Nullable<bool> IsIndia { get; set; }
        public Nullable<bool> IsPPNApplicable { get; set; }
        public Nullable<decimal> PPNPackageDiscount { get; set; }
        public Nullable<int> RejectionCount { get; set; }
        public Nullable<System.DateTime> RejectionDateTime { get; set; }
        public string PPNRemarks { get; set; }
        public int StateIDAutocomplete { get; set; }
        public string EmpanelmentRequestReceivedDate { get; set; }
        public int DistrictIDAutocomplete { get; set; }
        public int CityIDAutocomplete { get; set; }
        public int PinCodeIDAutocomplete { get; set; }
        public string AddressAutocomplete { get; set; }
        public string LandmarkAutocomplete { get; set; }
        public string TownNameAutocomplete { get; set; }
        public string SuperVisorUpdateAfterEmpanelmentRequest { get; set; }
        public int ProviderGroupID { get; set; }
        public string ProviderGroupName { get; set; }
        public IEnumerable<MasDTO> LstProviderGroup { get; set; }
        //--------------------------------
        public string State { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string Area { get; set; }
        public string PinCode { get; set; }
        public string CategoryName { get; set; }
        public string GuestUserRole { get; set; }
        public string GuestRoleStatus { get; set; }
        public string ConfigurePPNRate { get; set; }
        public string UpdatePPNRate { get; set; }
        public decimal SOCVersionIDPPN { get; set; }
        public decimal SOCLevelfourVersionID { get; set; }
        public IEnumerable<MasDTO> LstGuestRoleStatus { get; set; }
        public IEnumerable<MasDTO> LstRejectionStatus { get; set; }
        public IEnumerable<MasDTO> LstClarificationStatus { get; set; }

        //--------------------------------
        ////[EntlibRequired]
        public Nullable<int> PinCodeID { get; set; }
        // [EntlibRequired(MessageTemplate = "Longitude cannot be null")]
        public string Longitude { get; set; }
        // [EntlibRequired(MessageTemplate = "Lattitude cannot be null")]
        public string Lattitude { get; set; }
        // [EntlibRequired(MessageTemplate = "IIBD cannot be null")]        
        public string IIBID { get; set; }
        public Nullable<bool> IsNetwork { get; set; }
        public Nullable<int> RenewalCount { get; set; }

        public string Ownership { get; set; }
        public string ProviderStatus { get; set; }
        public string ProviderStatusNonToNet { get; set; }
        public int EmpanelmentSectionID { get; set; }
        public string UniqueProviderID { get; set; }

        //EmpanelmentFlowproperty
        public string ProRefTypeEmpanelmentFlowproperty { get; set; }
        public string StatusIDEmpanelmentFlowproperty { get; set; }
        public string WorkItemNoEmpanelmentFlowproperty { get; set; }
        public string ProviderRefNoEmpanelmentFlowproperty { get; set; }
        public string TypeEmpanelmentFlowproperty { get; set; }
        public string UserEmpanelmentFlowproperty { get; set; }
        public string ProvideridEmpanelmentFlowproperty { get; set; }
        public string RoleEmpanelmentFlowproperty { get; set; }
        public string RoleName { get; set; }
        public string SectionEmpanelmentFlowproperty { get; set; }
        public string EmpanelmentSectionIDEmpanelmentFlowproperty { get; set; }

        //EmpanelmentFlowproperty
        public string Guestuserremarks { get; set; }
        public string Guestuserstatustext { get; set; }
        //public int? StatusID { get; set; }
        //public int WorkFlowId { get; set; }
        public string SupervisorAction { get; set; }
        public ProviderWorkFlowActivityLog ProviderWorkFlowActivityLog { get; set; }
        public List<ProviderWorkFlowActivityLog> ListProviderWorkFlowActivityLog { get; set; }
        public Documents documents { get; set; }
        public MstCommonType MstCommonModel { get; set; }
        public string ProviderType { get; set; }
        public string ProviderCatagory { get; set; }
        public string IrregularityObservedDocuments { get; set; }
        public string InvestigationFiles { get; set; }

        public string GrvRefCode { get; set; }


        public RegisterRequestModel RegisterRequestModel { get; set; }
        public RegisterHistoryModel RegisterHistoryModel { get; set; }
        //public GrvResponse GrvResponse { get; set; }
        public IEnumerable<Remarksmodel> Remarksmodel { get; set; }
        public RemarksToProviderModel RemarksToProviderModel { get; set; }
        public List<ProviderGrid> ProviderGrid { get; set; }

        public List<ProviderTerminationList> ProviderTerminationLst { get; set; }
        public ProviderTermination ProviderTerminationModel { get; set; }
        public string ProviderTerminationReason { get; set; }
        public string UserName { get; set; }
        public string StatusName { get; set; }
        public string WorkItemNo { get; set; }
        public string RevokingUserName { get; set; }
        public string AssigningUserName { get; set; }
        public string CurrentRoleName { get; set; }
        public string DeoAction { get; set; }


        //public List<GrvRequestHistory> GrvRequestHistories { get; set; }
        //public List<GrvResponse> GrvResponseList { get; set; }   
        public string VoluntaryTerminationReason { get; set; }
        public string VoluntaryTerminationDocs { get; set; }
        public string SupervisorExplainationForVT { get; set; }
        public bool InitiateVoluntaryTermination { get; set; }
        public string ProviderRefNo { get; set; }
        public DateTime? AddToWatchlistDateTime { get; set; }
        public string AddToWatchlistRemarks { get; set; }
        public DateTime? TemporarySuspensionDateTime { get; set; }
        public string TemporarysuspensionID { get; set; }
        public string TemporarySuspensionRemarks { get; set; }
        public DateTime? TempSuspLetterDispatchDateTime { get; set; }
        public DateTime? InvestigationAssignedDateTime { get; set; }
        public string AssignedTo { get; set; }
        public DateTime? InvestigationIntimationLetterSentDate { get; set; }
        public DateTime? InvestigationDateTime { get; set; }
        public string InvestigatorRemarks { get; set; }
        public DateTime? ShowCauseNoticeIssuedDateTime { get; set; }
        public string ShowCauseNoticeRemarks { get; set; }
        public DateTime? ShowCauseNoticeExplainationDateTime { get; set; }
        public string ShowCauseNoticeExplainationRemarks { get; set; }
        public int DispatchID { get; set; }
        public string ProviderActionOnShowCauseNotice { get; set; }
        public DateTime? ActionOnShowCauseNoticeDateTime { get; set; }
        public string FinalRemarks { get; set; }
        public string WorkFlowStatus { get; set; }
        public System.Guid? UserID { get; set; }
        public string User { get; set; }

        public DateTime? CreatedDateTime { get; set; }
        public DateTime FilteringDateTime { get; set; }
        public bool IsValid { get; set; }
        public string ServiceRequestNoofmodification { get; set; }
        public string Remarksofmodification { get; set; }
        public ProviderAccreditationDetail providerAccreditationDetail { get; set; }
        public List<ProviderAccreditationDetail> providerAccreditationDetailS { get; set; }
        public ProviderDetails providerDetails { get; set; }
        public ProviderDocketDetails providerDocketDetails { get; set; }
        public ProviderRegDetails providerRegDetails { get; set; }
        public DispatchDetails dispatchDetails { get; set; }
        public Address objProviderAddress { get; set; }
        public ProviderBank objProviderBank { get; set; }
        public ProviderEmpHistory objProviderEmpHistory { get; set; }
        public string SectionId { get; set; }
        public ProviderIT providerIT { get; set; }
        public IEnumerable<MasDTO> MstCommonType { get; set; }
        public IEnumerable<MasDTO> MstAccrediationtype { get; set; }
        public IEnumerable<MasDTO> MstAccrediationName { get; set; }
        public IEnumerable<MasDTO> MstPrivateNature { get; set; }
        public ProviderSectionD ProviderSectionDs { get; set; }
        public ProviderSectionI objProviderSectionI { get; set; }
        public AllControl AllControl { get; set; }
        public DateTime DateofApplication { get; set; }

        public ProviderSOCVersionDetail ProviderSOCVersionDetail { get; set; }
        public ProviderSectionG objProviderSectionG { get; set; }
        public ProviderSectionH ProviderSectionHs { get; set; }
        public ProviderSectionE ProviderSectionEs { get; set; }
        public SectionA SectionA { get; set; }
        public SectionB SectionB { get; set; }
        public SectionC SectionC { get; set; }
        public SectionF SectionF { get; set; }
        public SectionJ SectionJ { get; set; }
        public List<SectionA> ListSectionA { get; set; }
        public List<SectionB> ListSectionB { get; set; }
        public List<SectionC> ListSectionC { get; set; }
        public List<ProviderSectionD> ListProviderSectionDs { get; set; }
        public List<ProviderSectionE> ListProviderSectionEs { get; set; }
        public List<SectionF> ListSectionF { get; set; }
        public List<ProviderSectionG> ListobjProviderSectionG { get; set; }
        public List<ProviderSectionH> ListProviderSectionHs { get; set; }
        public List<ProviderSectionI> ListobjProviderSectionI { get; set; }
        public List<SectionJ> ListSectionJ { get; set; }

        public IEnumerable<MasDTO> LstMstBaranchs { get; set; }
        public List<MasDTO> LstAllBank { get; set; }
        public IEnumerable<MasDTO> LstMstBanks { get; set; }
        public IEnumerable<MasDTO> LstAllBranch { get; set; }
        public IEnumerable<MasDTO> LstAllStates { get; set; }
        public IEnumerable<MasDTO> LstAllCountries { get; set; }
        public IEnumerable<MasDTO> LstAllDistricts { get; set; }
        public IEnumerable<MasDTO> LstAllCities { get; set; }
        public IEnumerable<MasDTO> LstAllAreas { get; set; }
        public List<MasDTO> LstAllTpas { get; set; }
        public List<MasDTO> LstAllPrtIns { get; set; }
        public List<MasDTO> LstAllGovtSchemes { get; set; }
        public IEnumerable<MasDTO> LstProviderStatus { get; set; }
        public IEnumerable<MasDTO> LstFENames { get; set; }
        public ProviderDeempanelment objProviderDeempanelment { get; set; }
        public IEnumerable<MasDTO> LstEANames { get; set; }

        public ProviderInspection ProviderInspections { get; set; }
        public ProviderApplication ProviderApplication { get; set; }
        public List<ProviderApplication> LstProviderApplication { get; set; }
        //public ProviderSOC ProviderSOC { get; set; }
        public ProviderAction ProviderAction { get; set; }
        public List<ProviderAction> lstProviderAction { get; set; }
        public ProviderPPNRateDetail ProviderPPNRateDetail { get; set; }
        public List<ProviderPPNRateDetail> LstProviderPPNRateDetail { get; set; }
        public ProviderPPNRate ProviderPPNRate { get; set; }
        public List<ProviderPPNRate> LstProviderPPNRate { get; set; }
        public ProviderMOU ProviderMOU { get; set; }
        public ProviderMOURemarks ProviderMOURemarks { get; set; }
        public CascadingDropdownModel CascadingDropdownModel { get; set; }
        public PPNRoomMapping PPNRoomMapping { get; set; }
        public List<PPNRoomMapping> LstPPNRoomMapping { get; set; }
        public ProviderPPNExculdeLevels ProviderPPNExculdeLevels { get; set; }
        public List<ProviderPPNExculdeLevels> LstProviderPPNExculdeLevels { get; set; }
        public IEnumerable<MasDTO> LstPPNRooms { get; set; }
        public IEnumerable<MasDTO> LstPPNCategory { get; set; }
        public IEnumerable<MasDTO> LstPPNAilment { get; set; }
        public IEnumerable<MasDTO> LstPPNHospital { get; set; }

        public ProviderWelcomeKit ProviderWelcomeKit { get; set; }

        public IEnumerable<MasDTO> LstAssignGrades { get; set; }
        public IEnumerable<MasDTO> LstEmpanelmentApplicationVerified { get; set; }
        public IEnumerable<MasDTO> LstInspectionDoneBy { get; set; }
        public IEnumerable<MasDTO> LstMOU_Compliance { get; set; }
        public IEnumerable<MasDTO> LstEmpanelemntSOCAndTariff { get; set; }
        public IEnumerable<MasDTO> LstSOCandTariff { get; set; }

        //public virtual List<ProviderWorkFlowActivityLog> tblProviderWorkFlowActivityLog { get; set; }
        public virtual ICollection<ProviderWorkFlowActivityLog> tblProviderWorkFlowActivityLogs { get; set; }
        public int SOCConfigVersionID { get; set; }
        public string ProviderReferenceID { get; set; }
        public string HospitalID { get; set; }

        //properties added for workflow
        public Guid? WorkFlowID { get; set; }
        public Nullable<int> StatusID { get; set; }
        public WorkFlowTemp WorkFlowTemp { get; set; }

        public string Status { get; set; }
        public string workFlowType { get; set; }

        public string GovtSchemes { get; set; }
        public string TPAs { get; set; }
        public string PrivateInsurers { get; set; }
        public string PPNValue { get; set; }

        public string SectionName { get; set; }

        public bool NIC { get; set; }
        public bool OIC { get; set; }
        public bool NIA { get; set; }
        public bool UIIC { get; set; }

        public string CurrentSectionName { get; set; }

        public virtual NonNetworkHospitalDetails nonNetworkHospitalDetails { get; set; }
        public List<ContactDetails> ContactDetails { get; set; }

        public Nullable<int> ProviderTypeID { get; set; }

        public Nullable<int> ProviderCategoryID { get; set; }
        public Nullable<int> ProviderSubCategoryID { get; set; }
        public string CountryType { get; set; }
        public int? CountryTypeID { get; set; }
        public IEnumerable<MasDTO> LstProviderType { get; set; }
        public IEnumerable<MasDTO> LstProviderCategory { get; set; }
        public IEnumerable<MasDTO> LstProviderSubCategory { get; set; }

        //Added property for Dynamic Binding

        public string ProviderSpecificNames { get; set; }
        // for bulk print
        public Nullable<System.DateTime> BulkLetterDateTime { get; set; }
        public string LetterType { get; set; }
        public DateTime Letterfromdate { get; set; }
        public DateTime Lettertodate { get; set; }
        public string InsuranceCompanyName { get; set; }
        public string InsuranceCompanyNameinWords { get; set; }
        public string ModuleName { get; set; }


        //For  TAT
        public int? ProcessName { get; set; }
        public int? TATFromStatus { get; set; }
        public int? TATToStatus { get; set; }
        public int? InternalTATTime { get; set; }
        public int? ExternalTATTime { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public int? TatProviderID { get; set; }
        public string CurrentProcess { get; set; }
        public string FromStatusTAT { get; set; }
        public string ToStatusTAT { get; set; }
        public string TATEffectiveFromDate { get; set; }
        public List<MasDTO> LoadAllProcessForProvider { get; set; }
        public List<MasDTO> LoadFromStatus { get; set; }
        public List<MasDTO> LoadToStatus { get; set; }
        public string TATAction { get; set; }


        public string SearchTypeForProvider { get; set; }
        public string EditTypeForProvider { get; set; }
        public string ReviseSOCEditType { get; set; }
        public string NIAFileName { get; set; }
        public string OICFileName { get; set; }
        public string NICFileName { get; set; }
        public string UIICFileName { get; set; }
        public bool IsInspectionDoneOrNot { get; set; }


        public int SerialNo { get; set; }
        public decimal GroupID { get; set; }
        public string NetworkType { get; set; }
        public string OrganizationCode { get; set; }
        public List<MasDTO> LstOrganization { get; set; }
        public string PartyCode { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }

        public List<HospitalLevel5Model> LstHospitalLevel5Model { get; set; }
        public List<ProviderSOCConfig> LstProviderSOCConfig { get; set; }
        public decimal? SOC_VersionID { get; set; }
        public int levelfivedatacount { get; set; }
        public List<ProviderRoomType> LstProviderRoomType { get; set; }
        public bool IsSOC_Applicable { get; set; }
        public List<MasDTO> LstIRDAVersions { get; set; }
        public int VersionCount { get; set; }

        //SOC Discount
        public Nullable<bool> IsDiscountApplicable { get; set; }
        public Nullable<int> DiscountTypeID { get; set; }
        public string SOC_DiscountRemarks { get; set; }
        public string DiscountType { get; set; }
        public bool IsFinalBillApp { get; set; }
        public bool IsVolumePaymentApp { get; set; }
        public bool IsEarlyPaymentApp { get; set; }
        public List<int> ExcludedLevels { get; set; }
        public int FinalBillDiscount { get; set; }
        public string DiscountDetailsAvail { get; set; }

        public virtual List<ProviderDiscount> tblProviderDiscounts { get; set; }
        public virtual List<ProviderDiscount> tblProviderDiscounts1 { get; set; }
        public virtual List<ProviderDiscount> tblProviderDiscounts2 { get; set; }
        public virtual List<ProviderDiscount> tblProviderDiscountsCategory { get; set; }
        public List<ProviderDiscount> tblProviderDiscountsnew { get; set; }

        public string DEORemarks { get; set; }
        public decimal? SOCConfigID { get; set; }

        public bool? IsRMO { get; set; }
        public bool? IsQualifiedNurse { get; set; }
        public bool? IsRecordsMaintained { get; set; }
        public List<AuditLogForSOCConfig> tblAuditLoglst { get; set; }
        public AuditLogForSOCConfig tblAuditLog { get; set; }
    }

    public class ContactDetails
    {
        public string AdminstrativeHead_ContactNo { get; set; }
        public string AdministrativeHead_FaxNo { get; set; }
        public string AdminstrativeHead_EmailId { get; set; }
        public List<string> lstAdminstrativeHead_ContactNo { get; set; }
    }

    public class NonNetworkHospitalDetails
    {
        public string HospitalID { get; set; }
        // public Nullable<System.Guid> UserID { get; set; }
        public string ProviderName { get; set; }
        public string Address { get; set; }
        public Nullable<int> StateID { get; set; }
        public Nullable<int> Country { get; set; }
        public Nullable<int> CityID { get; set; }
        public Nullable<int> DistrictID { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public Nullable<int> PinCodeID { get; set; }
        public string AdminstrativeHead_ContactNo { get; set; }
        public string AdministrativeHead_FaxNo { get; set; }
        public string AdminstrativeHead_EmailId { get; set; }
        public string OwnerShip_Nature { get; set; }
        public string IIBID { get; set; }
        public string RegistrationNumber { get; set; }
        public string RegisteringBody { get; set; }
        public List<string> lstAdminstrativeHead_ContactNo { get; set; }
        public IEnumerable<MasDTO> MstCommonType { get; set; }
        public IEnumerable<MasDTO> LstAllStates { get; set; }
        public IEnumerable<MasDTO> LstAllDistricts { get; set; }
        public IEnumerable<MasDTO> LstAllCities { get; set; }
    }


    public class ProviderTerminationList
    {
        public decimal ProviderTerminationID { get; set; }
        public string HospitalID { get; set; }
        public decimal ProviderID { get; set; }
        public string ProviderName { get; set; }
        public string TerminationID { get; set; }
        public string ProviderRemarks { get; set; }
        public string ProviderFiles { get; set; }
        public string SupervisorRemarks { get; set; }
        public string SupervisorFiles { get; set; }
        public Nullable<bool> IsSOCModified { get; set; }
        public Nullable<decimal> OrganizationID { get; set; }
        public string OrganizationRemarks { get; set; }
        public Nullable<decimal> DispatchID { get; set; }
        public string Status { get; set; }
        public string StatusID { get; set; }
        public string Portalletter { get; set; }
        public string User { get; set; }
        public string TerminationLetter { get; set; }
        public Nullable<System.Guid> UserID { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string DMSReferenceNumber { get; set; }
        public string IndexNumber { get; set; }
        public string SupervisorDMSReferenceNumber { get; set; }
        public string SupervisorIndexNumber { get; set; }
        public string WorkItemNo { get; set; }
        public bool? IsNetwork { get; set; }

    }
    public class ProviderTerminationListL
    {
        public ProviderTerminationListL()
        {
            TerminationList = new List<ProviderTerminationList>();
        }
        public List<ProviderTerminationList> TerminationList { get; set; }
    }

    public class ProviderGrid
    {
        public int ProviderID { get; set; }
        // [EntlibRequired(MessageTemplate = "Provider Name cannot be null")]
        public string ProviderName { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public string WorkFlowStatus { get; set; }
        public string TerminationId { get; set; }
    }
    public class NonNetworkHospital
    {
        public int HospitalID { get; set; }
        public string HospitalName { get; set; }
        public string HospitalAddress { get; set; }
        public Nullable<int> StateID { get; set; }
        public string StateName { get; set; }
        public Nullable<int> DistrictID { get; set; }
        public string DistrictName { get; set; }
        public Nullable<int> CityID { get; set; }
        public string CityName { get; set; }
        public Nullable<int> PinCodeID { get; set; }
        public string PinCode { get; set; }
        public string PhoneNumber { get; set; }
        public string HospitalEmailID { get; set; }
        public string FaxNumber { get; set; }
        public string Ownership { get; set; }
        public string NetworkType { get; set; }
        public string HospitalCategory { get; set; }
        public string IIBID { get; set; }
        public string RegistrationNumber { get; set; }
        public string RegisteringBody { get; set; }


        public IEnumerable<MasDTO> LstAllStates { get; set; }
        public IEnumerable<MasDTO> LstAllDistricts { get; set; }
        public IEnumerable<MasDTO> LstAllCities { get; set; }
    }
    public class RemarksToProviderModel
    {
        public string GrvRefCode { get; set; }
        public string ResponseUserName { get; set; }
        public string ResponseRemarks { get; set; }
        public string ResponseFile { get; set; }
        public string Status { get; set; }
        public Nullable<System.DateTime> ModifiedDateTIme { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public decimal? ActivityProviderID { get; set; }
        public string ActivityStatename { get; set; }
        public string ActivityRemarks { get; set; }
        public string ActivityUsername { get; set; }
        public string DMSReferenceNumber { get; set; }
        public string IndexNumber { get; set; }
    }
    public class ProviderCategorization
    {
        public ProviderCategorization()
        {
            LstProviderCategory = new List<ProviderCategorys>();
            LstProviderSubCategory = new List<ProviderSubCategorys>();
        }

        public string ProviderType { get; set; }
        public List<ProviderCategorys> LstProviderCategory { get; set; }
        public List<ProviderSubCategorys> LstProviderSubCategory { get; set; }
        public string UserName { get; set; }
        public List<MasDTO> LstCategory { get; set; }
        public IEnumerable<MasDTO> LstProviderType { get; set; }
        public IEnumerable<MasDTO> LstProviderCategoryDDN { get; set; }
        public IEnumerable<MasDTO> LstProviderSubcategoryDDN { get; set; }
    }
    public class ProviderCategorizationL
    {
        public ProviderCategorizationL()
        {
            Categorization = new List<ProviderCategorization>();
        }
        public List<ProviderCategorization> Categorization { get; set; }

    }
    public class ProviderCategorys
    {
        public int ProviderCategoryID { get; set; }
        public string ProviderCategoryName { get; set; }
        public int ProviderTypeID { get; set; }
        public bool Valid { get; set; }
    }
    public class Remarksmodel
    {
        public string Status { get; set; }
        public string PartialHeading { get; set; }
        public string RemarksLabel { get; set; }
        public string DisputeRemarks { get; set; }
        public string GrvID { get; set; }
        public int ID { get; set; }
        public DateTime Datetime { get; set; }
        public IEnumerable<ViewDocumentModel> ViewDocuments { get; set; }
    }
    public class ViewDocumentModel
    {
        public string ViewDocumentName { get; set; }
        public string ViewDocument { get; set; }
        public string FileName { get; set; }
        public int? IndexNumber { get; set; }
    }
    public class ProviderSubCategorys
    {
        public int ProviderSubCategoryID { get; set; }
        public string ProviderCategory { get; set; }
        public string ProviderSubCategoryName { get; set; }
        public int ProviderTypeID { get; set; }
        public bool Valid { get; set; }
        public List<MasDTO> LstCategory { get; set; }
    }

    public class ProviderGroups
    {
        public decimal ProviderGroupID { get; set; }
        public string GroupName { get; set; }
        public Nullable<decimal> AddressID { get; set; }
        public string Remarks { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public string GroupType { get; set; }
        public decimal? ProviderID { get; set; }
        public int SerialNo { get; set; }
        public int NoOfHospitals { get; set; }
        public string HospitalName { get; set; }
        public string HospitalStatus { get; set; }
        public string HospitalID { get; set; }
        public string NetworkType { get; set; }
        public IEnumerable<MasDTO> LstAllStates { get; set; }
        public IEnumerable<MasDTO> LstAllDistricts { get; set; }
        public IEnumerable<MasDTO> LstAllCities { get; set; }
        public Address Address { get; set; }

        public string PinCodeValue { get; set; }
    }
    public class ProviderGroupsL
    {
        public ProviderGroupsL()
        {
            Provgroups = new List<ProviderGroups>();
        }
        public List<ProviderGroups> Provgroups { get; set; }
    }
    public class ProviderGroupLog
    {
        public decimal ProviderGroupLogID { get; set; }
        public Nullable<decimal> ProviderGroupMappingID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<bool> IsAttached { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
    }

    public class ProviderGroupMapping
    {
        public decimal ProviderGroupMappingID { get; set; }
        public Nullable<decimal> ProviderGroupID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<System.DateTime> AttachedDate { get; set; }
        public string AttachedBy { get; set; }
        public Nullable<bool> IsAttached { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
    }

    public class ProviderModelForPartyCode
    {
        public string Insurance_Company { get; set; }
        public string Provider_Code { get; set; }
        public string Provider_Name { get; set; }
        public string Provider_Address { get; set; }
        public string Provider_State { get; set; }
        public string Provider_District { get; set; }
        public string Provider_City { get; set; }
        public string Provider_PinCode { get; set; }
        public string Party_Code { get; set; }
    }

    public class DownloadProcessingFileForPartyCode
    {
        public string Insurance_Company { get; set; }
        public string Provider_Code { get; set; }
        public string Provider_Name { get; set; }
        public string Provider_Address { get; set; }
        public string Provider_State { get; set; }
        public string Provider_District { get; set; }
        public string Provider_City { get; set; }
        public string Provider_PinCode { get; set; }
        public string Party_Code { get; set; }
        public string Remarks { get; set; }
    }

    public class ProviderModelForIIBCode
    {
        public string Provider_Code { get; set; }
        public string Provider_Name { get; set; }
        public string Provider_Address { get; set; }
        public string Provider_State { get; set; }
        public string Provider_District { get; set; }
        public string Provider_City { get; set; }
        public string Provider_PinCode { get; set; }
        public string Rohini_Code { get; set; }
    }

    public class DownloadProcessingFileForIIBCode
    {
        public string Provider_Code { get; set; }
        public string Provider_Name { get; set; }
        public string Provider_Address { get; set; }
        public string Provider_State { get; set; }
        public string Provider_District { get; set; }
        public string Provider_City { get; set; }
        public string Provider_PinCode { get; set; }
        public string Rohini_Code { get; set; }
        public string Remarks { get; set; }
    }

    public class MstSOCLevelOne
    {
        public MstSOCLevelOne()
        {
            this.MstSOCLevelTwoes = new List<MstSOCLevelTwo>();
        }

        public long LeveloneID { get; set; }
        public string LevelOneCode { get; set; }
        public string LevelOne { get; set; }
        public Nullable<decimal> SOC_VersionID { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual List<MstSOCLevelTwo> MstSOCLevelTwoes { get; set; }
        public virtual ProviderSOCConfig ProviderSOCConfig { get; set; }
    }

    public class MstSOCLevelTwo
    {
        public MstSOCLevelTwo()
        {
            this.MstSOCLevelThrees = new List<MstSOCLevelThree>();
        }

        public long LevelTwoID { get; set; }
        public Nullable<long> LeveloneID { get; set; }
        public string LevelTwoCode { get; set; }
        public string LevelTwo { get; set; }

        public MstSOCLevelOne tblMstSOCLevelOne { get; set; }
        public List<MstSOCLevelThree> MstSOCLevelThrees { get; set; }
    }

    public class MstSOCLevelThree
    {
        public MstSOCLevelThree()
        {
            this.MstSOCLevelFours = new List<MstSOCLevelFour>();
        }

        public long LevelThreeID { get; set; }
        public Nullable<long> LeveltwoID { get; set; }
        public string LevelThreeCode { get; set; }
        public string LevelThree { get; set; }
        public Nullable<int> LOS { get; set; }
        public string Remarks { get; set; }

        public List<MstSOCLevelFour> MstSOCLevelFours { get; set; }
        public MstSOCLevelTwo MstSOCLevelTwo { get; set; }
    }

    public class MstSOCLevelFour
    {
        public long LevelFourID { get; set; }
        public Nullable<long> LevelThreeID { get; set; }
        public string LevelFourHiTPACode { get; set; }
        public string LevelFour { get; set; }
        public Nullable<decimal> SOC_VersionID { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public string LevelThreeCode { get; set; }
        public string LevelThree { get; set; }
        public string LevelTwoCode { get; set; }
        public string LevelTwo { get; set; }
        public string LevelOneCode { get; set; }
        public string LevelOne { get; set; }

        public MstSOCLevelThree MstSOCLevelThree { get; set; }
        public ProviderSOCConfig ProviderSOCConfig { get; set; }

        public string ActionType { get; set; }
    }
    public class ProviderSOCConfig
    {
        public ProviderSOCConfig()
        {
            this.MstSOCLevelFours = new List<MstSOCLevelFour>();
            this.MstSOCLevelOnes = new List<MstSOCLevelOne>();
        }
        public decimal ProviderSOCConfigID { get; set; }
        public decimal VersionId { get; set; }
        public string VersionNumber { get; set; }
        public Nullable<System.DateTime> EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public Nullable<int> Type { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> CreatedDatetime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDatetime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public int? SerialNumber { get; set; }
        public string IRDAVersionNumber { get; set; }
        public decimal? L4VersionID { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int VersionCount { get; set; }
        public string SocType { get; set; }
        public List<MstSOCLevelFour> MstSOCLevelFours { get; set; }
        public List<MstSOCLevelOne> MstSOCLevelOnes { get; set; }
        public decimal? SOCVersionID { get; set; }
        public int RecordCount { get; set; }
    }

    public class IRDAMasterModel
    {
        public IRDAMasterModel()
        {
            MstSOCLevelFour = new List<MstSOCLevelFour>();
        }

        public Nullable<decimal> SOC_VersionID { get; set; }

        public long LeveloneID { get; set; }
        public string LevelOneCode { get; set; }
        public string LevelOne { get; set; }

        public long LevelTwoID { get; set; }
        public string LevelTwoCode { get; set; }
        public string LevelTwo { get; set; }

        public long LevelThreeID { get; set; }
        public string LevelThreeCode { get; set; }
        public string LevelThree { get; set; }
        public Nullable<int> LOS { get; set; }
        public string Remarks { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string status { get; set; }
        public List<MstSOCLevelFour> MstSOCLevelFour { get; set; }

        public int RecordCount { get; set; }
    }

    public class ProviderRoomType
    {
        public ProviderRoomType()
        {
            MstSOCLevelFives = new List<MstSOCLevelFive>();
            MstSOCLevelFive_RoomMapping = new List<MstSOCLevelFive_RoomMapping>();
        }
        public decimal? SOCConfigVersionID { get; set; }
        public int ProviderRoomTypeID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public string RoomName { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public decimal? SOCVersionID { get; set; }
        public Providers Providers { get; set; }
        public List<MstSOCLevelFive> MstSOCLevelFives { get; set; }
        public List<MstSOCLevelFive_RoomMapping> MstSOCLevelFive_RoomMapping { get; set; }
    }

    public class MstSOCLevelFive
    {
        public MstSOCLevelFive()
        {
            ProviderRoomType = new ProviderRoomType();
            MstSOCLevelFour = new MstSOCLevelFour();
        }
        public long LevelFiveID { get; set; }
        public Nullable<long> LevelFourID { get; set; }
        public string LevelFiveCode { get; set; }
        public string LevelFive { get; set; }
        public Nullable<decimal> Charges { get; set; }
        public Nullable<int> LOS { get; set; }
        public Nullable<int> ProviderRoomTypeID { get; set; }

        public MstSOCLevelFour MstSOCLevelFour { get; set; }
        public ProviderRoomType ProviderRoomType { get; set; }
    }

    public class MstSOCLevelFive_RoomMapping
    {
        public MstSOCLevelFive_RoomMapping()
        {
            ProviderRoomType = new ProviderRoomType();
        }

        public long RoomMappingID { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public Nullable<int> ProviderRoomTypeID { get; set; }
        public Nullable<decimal> Charges { get; set; }
        public string RoomName { get; set; }
        public ProviderRoomType ProviderRoomType { get; set; }
    }

    public class ProviderDiscount
    {
        public ProviderDiscount()
        {
            this.tblProviderFinalBillDiscounts = new List<ProviderFinalBillDiscount>();
        }

        public decimal ProviderDiscountID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<int> DiscountTypeID { get; set; }
        public Nullable<int> FromValue { get; set; }
        public Nullable<int> ToValue { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<long> LeveloneID { get; set; }
        public string Type { get; set; }
        public string LeveloneDescription { get; set; }
        public string SrNo { get; set; }
        public string LevelOneCode { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }

        public virtual MstCommonType tblMstCommonType { get; set; }
        public virtual MstSOCLevelOne tblMstSOCLevelOne { get; set; }
        public virtual Providers tblProvider { get; set; }
        public virtual List<ProviderFinalBillDiscount> tblProviderFinalBillDiscounts { get; set; }
    }

    public class ProviderDiscountGrid
    {
        public Nullable<int> FromValue { get; set; }
        public Nullable<int> ToValue { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public decimal ProviderDiscountID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
    }
    public class ProviderExcludedLevels
    {
        public decimal ProviderFinalBillDiscountID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<int> LevelID { get; set; }

    }

    public class ProviderFinalBillDiscount
    {
        public decimal ProviderFinalBillDiscountID { get; set; }
        public Nullable<decimal> ProviderDiscountID { get; set; }
        public Nullable<long> LeveloneID { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }

        public virtual MstSOCLevelOne tblMstSOCLevelOne { get; set; }
        public virtual ProviderDiscount tblProviderDiscount { get; set; }
    }

    public class DiscountCategoryGrid
    {
        public Nullable<int> SrNo { get; set; }
        public string LevelOneCode { get; set; }
        public Nullable<int> LevelOneId { get; set; }
        public string LevelOneDescription { get; set; }
        public Nullable<decimal> Discount { get; set; }
    }
    public class DownloadLevel4Model
    {
        public string Level1_Code { get; set; }
        public string Level1 { get; set; }
        public string Level2_Code { get; set; }
        public string Level2 { get; set; }
        public string Level3_Code { get; set; }
        public string Level3 { get; set; }
        public string Remarks { get; set; }
        public string LOC { get; set; }
        public string L4_HITPA_Code { get; set; }
        public string L4_HITPA_Service_Name { get; set; }
    }
    public class ProcessedLevel4Model
    {
        public string Level1_Code { get; set; }
        public string Level1 { get; set; }
        public string Level2_Code { get; set; }
        public string Level2 { get; set; }
        public string Level3_Code { get; set; }
        public string Level3 { get; set; }
        public string Remarks { get; set; }
        public string LOC { get; set; }
        public string L4_HITPA_Code { get; set; }
        public string L4_HITPA_Service_Name { get; set; }
        public string Status { get; set; }
    }
    public class ProcessedLevel3Model
    {
        public string Level1_Code { get; set; }
        public string Level1 { get; set; }
        public string Level2_Code { get; set; }
        public string Level2 { get; set; }
        public string Level3_Code { get; set; }
        public string Level3 { get; set; }
        public string Remarks { get; set; }
        public string LOS { get; set; }
        public string Status { get; set; }
    }

    public class DownloadLevel3Model
    {
        public string Level1_Code { get; set; }
        public string Level1 { get; set; }
        public string Level2_Code { get; set; }
        public string Level2 { get; set; }
        public string Level3_Code { get; set; }
        public string Level3 { get; set; }
        public string Remarks { get; set; }
        public string LOS { get; set; }
    }
    public class ProcessedPPNModel
    {
        public string SLNO { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string ProcedureCode { get; set; }
        public string ProcedureName { get; set; }
        public string LOS { get; set; }
        public string Inclusion { get; set; }
        public string Exclusion { get; set; }
        public string SpecialCondition { get; set; }
        public string Status { get; set; }


    }

    public class HospitalLevel5Model
    {
        public HospitalLevel5Model()
        {
            tblMstSOCLevelFive_RoomMapping = new List<MstSOCLevelFive_RoomMapping>();
            MstSOCLevelFive_RoomMapping = new List<MstSOCLevelFive_RoomMapping>();

        }
        public int ProviderID { get; set; }
        public long LevelFiveID { get; set; }
        public Nullable<long> LevelFourID { get; set; }
        public string LevelFourDescription { get; set; }
        public string LevelFourHITPACode { get; set; }
        public string LevelFiveCode { get; set; }
        public string LevelFive { get; set; }
        public Nullable<decimal> Charges { get; set; }
        public Nullable<int> LOS { get; set; }

        public int? ProviderRoomTypeID { get; set; }
        public string RoomName { get; set; }

        public string Category { get; set; }

        public decimal? SOC_VersionID { get; set; }
        public bool? IsValid { get; set; }
        public MstSOCLevelFour MstSOCLevelFour { get; set; }
        public ProviderRoomType ProviderRoomType { get; set; }
        public MstSOCLevelFive_RoomMapping SOCLevelFive_RoomMapping { get; set; }
        public List<MstSOCLevelFive_RoomMapping> tblMstSOCLevelFive_RoomMapping { get; set; }
        public List<MstSOCLevelFive_RoomMapping> MstSOCLevelFive_RoomMapping { get; set; }
        public List<MasDTO> LstProviderRoomType { get; set; }
        public MstSOCLevelFour tblMstSOCLevelFour { get; set; }
        public ProviderRoomType tblProviderRoomType { get; set; }
    }
    public class ProviderSOCVersionDetail
    {
        public ProviderSOCVersionDetail()
        {

            LstProviderRoomType = new List<ProviderRoomType>();
        }
        public bool IsSOCEditable { get; set; }
        public string ReviseSOC { get; set; }
        public decimal SOCVersionID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public int levelfivedatacount { get; set; }
        public bool IsSOCApplicable { get; set; }
        public Nullable<bool> IsDiscountApplicable { get; set; }
        public Nullable<bool> IsPPNApplicable { get; set; }
        public Nullable<bool> IsBillingConditionAppl { get; set; }
        public Nullable<decimal> ProviderSOCConfigID { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<decimal> PPNDiscount { get; set; }


        public List<ProviderDiscount> tblProviderDiscounts { get; set; }
        public List<ProviderPPNRate> tblProviderPPNRates { get; set; }
        public List<ProviderRoomType> LstProviderRoomType { get; set; }
        public ProviderSOCConfig tblProviderSOCConfig { get; set; }


        public int VersionCount { get; set; }
        public decimal? L4VersionID { get; set; }
        public int? StatusID { get; set; }
    }

    public class ProviderBillingPolicy
    {
        public ProviderBillingPolicy()
        {
            this.tblProviderBillingPolDetails = new List<ProviderBillingPolDetail>();
            this.tblProviderSpecialPatients = new List<ProviderSpecialPatient>();
            ProviderSOCVersionDetail = new ProviderSOCVersionDetail();
            this.hourlist = new List<MasDTO>();
        }

        public decimal BillingPolicyID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }
        public Nullable<bool> ISConfigureLOC { get; set; }
        public Nullable<int> CheckInFormat { get; set; }
        public Nullable<int> CheckOutFormat { get; set; }
        public Nullable<int> HalfDayDuration { get; set; }
        public Nullable<int> GracePeriod { get; set; }
        public Nullable<bool> IsSpecialPatientType { get; set; }
        public string UserName { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<int> Countrow { get; set; }
        public virtual Providers tblProvider { get; set; }
        public virtual List<ProviderBillingPolDetail> tblProviderBillingPolDetails { get; set; }
        public virtual List<ProviderSpecialPatient> tblProviderSpecialPatients { get; set; }
        public virtual ProviderSOCVersionDetail ProviderSOCVersionDetail { get; set; }
        public List<MasDTO> listDoaDot { get; set; }
        public string ConfigType { get; set; }
        public int ConfigTypeId { get; set; }
        public List<MasDTO> hourlist { get; set; }
        public bool IsEditable { get; set; }
        public Nullable<int> CheckInMinutes { get; set; }
        public Nullable<int> CheckOutMinutes { get; set; }
    }

    public class ProviderBillingPolDetail
    {
        public ProviderBillingPolDetail()
        {
            this.tblProviderBedTransferDetails = new List<ProviderBedTransferDetail>();
            this.tblProviderBillPolBedTransfers = new List<ProviderBillPolBedTransfer>();
            //    //this.tblProviderBillingPolHourlyCharges = new List<ProviderBillingPolHourlyCharge>();
            //    //this.tblProviderBillingPolNonWorkingDays = new HashSet<ProviderBillingPolNonWorkingDay>();
            //    //this.tblProviderBillingPolPublciHolidays = new HashSet<ProviderBillingPolPublciHoliday>();
        }


        public decimal BillingPolDetailsID { get; set; }
        public decimal NWBillingPolDetailsID { get; set; }
        public decimal PHBillingPolDetailsID { get; set; }
        public decimal HRBillingPolDetailsID { get; set; }
        public Nullable<decimal> BillingPolicyID { get; set; }
        public Nullable<bool> IsApplicable { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public string LevelName { get; set; }
        public Nullable<int> FactorType { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> Percentage { get; set; }
        public Nullable<int> NoOfVisitAllowed { get; set; }
        public Nullable<int> FromWorkingHours { get; set; }
        public Nullable<int> ToWorkingHours { get; set; }
        public Nullable<bool> IsDaysConfig { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<int> ConfigType { get; set; }
        public string FactorTypeVal { get; set; }
        public string BillingConfigType { get; set; }
        public string LevelVal { get; set; }
        public string FactorVal { get; set; }
        public Nullable<int> flatamountval { get; set; }
        public Nullable<int> percentamountval { get; set; }
        public Nullable<int> ChargeType { get; set; }
        public string ChargeTypeVal { get; set; }
        public string ConfigTypeVal { get; set; }
        public Nullable<int> ProviderID { get; set; }
        public Nullable<int> SOCVersionID { get; set; }
        public virtual MstSOCLevelFive tblMstSOCLevelFive { get; set; }
        public virtual List<ProviderBedTransferDetail> tblProviderBedTransferDetails { get; set; }
        public virtual ProviderBillingPolicy tblProviderBillingPolicy { get; set; }
        public virtual List<ProviderBillPolBedTransfer> tblProviderBillPolBedTransfers { get; set; }
        public virtual List<ProviderBillingPolHourlyCharge> tblProviderBillingPolHourlyCharges { get; set; }


        public List<ProviderBillingPolNonWorkingDay> tblProviderBillingPolNonWorkingDays { get; set; }
        public List<ProviderBillingPolPublciHoliday> tblProviderBillingPolPublciHolidays { get; set; }

        public IEnumerable<MasDTO> lstFactoryType { get; set; }
        public string ChargesType { get; set; }
        public Nullable<bool> IsOTCharges { get; set; }
        public Nullable<bool> IsOTSurgeonCharges { get; set; }
        public Nullable<bool> IsHourlyCharges { get; set; }
        public string BillingFactoryType { get; set; }
        public string Type { get; set; }
        public decimal? NonWorkingFlatAmount { get; set; }
        public string NonWorkingChargeType { get; set; }
        public decimal? PublicHDFlatAmount { get; set; }
        public string PublicHDChargeType { get; set; }
        public decimal? HighRiskFlatAmount { get; set; }
        public string HighRiskChargeType { get; set; }
        public Nullable<bool> IsNWHourlyCharges { get; set; }
        public Nullable<bool> IsPHHourlyCharges { get; set; }
        public Nullable<bool> IsHRHourlyCharges { get; set; }
        public string TabValue { get; set; }
        public List<MasDTO> lstLev { get; set; }
        public bool IsEditable { get; set; }
    }

    public class ProviderBillingPolHourlyCharge
    {
        public decimal BillingPolHourChargeID { get; set; }
        public Nullable<decimal> BillingPolDetailsID { get; set; }
        public Nullable<int> FromHours { get; set; }
        public Nullable<int> ToHours { get; set; }
        public Nullable<int> FactorType { get; set; }
        public string FactorTypeVal { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public string LevelFiveIDVal { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public string NewLevelVal { get; set; }
        public string NewFactorVal { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string strFromHours { get; set; }
        public string strToHours { get; set; }
        public string strAmount { get; set; }


    }


    public class ProviderBillingPolPublciHoliday
    {
        public decimal BillingPolHolidayID { get; set; }
        public Nullable<decimal> BillingPolDetailsID { get; set; }
        public DateTime HolidayDate { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }

        public string HolidayDateTime { get; set; }

    }
    public class RegisterRequestModel
    {
        public WorkFlowTemp WorkFlowTemp { get; set; }
        public RegisterRequestModel()
        {
            WorkFlowTemp = new WorkFlowTemp();
        }
        public decimal GrvRequestID { get; set; }
        public string GrvRefCode { get; set; }
        public string InteractionTypeCode { get; set; }
        public string ModuleTypeCode { get; set; }
        public string SubModuleTypeCode { get; set; }
        public string ReqestUserName { get; set; }
        public string ForUserName { get; set; }
        public Nullable<System.DateTime> RequestDateTIme { get; set; }
        public Nullable<System.DateTime> ModifiedDateTIme { get; set; }
        public string Status { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<decimal> MappedID { get; set; }
        public Nullable<int> StatusID { get; set; }
        public Nullable<System.Guid> WorkFlowID { get; set; }
        public string HospitalID { get; set; }
        public string WorkItemNo { get; set; }

    }
    public class ProviderBillingPolNonWorkingDay
    {
        public decimal BillingPolNonWorkingID { get; set; }
        public Nullable<decimal> BillingPolDetailsID { get; set; }
        public Nullable<int> NoOfVisitAllowed { get; set; }
        public Nullable<int> FromWorkingHours { get; set; }
        public Nullable<int> ToWorkingHours { get; set; }
        public Nullable<bool> IsDaysConfig { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<int> DayID { get; set; }

        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }

    }

    public class ProviderSpecialPatient
    {
        public ProviderSpecialPatient()
        {
            this.ProviderSpecialPatientDetails = new List<ProviderSpecialPatientDetail>();
        }

        public decimal SpecialPatientID { get; set; }
        public Nullable<decimal> BillingPolicyID { get; set; }
        public string PatientType { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public int ProviderId { get; set; }
        public int VersionId { get; set; }
        public Nullable<bool> IsSpecialDetails { get; set; }
        public virtual ProviderBillingPolicy ProviderBillingPolicy { get; set; }
        public virtual List<ProviderSpecialPatientDetail> ProviderSpecialPatientDetails { get; set; }
    }

    public class ProviderSpecialPatientDetail
    {

        public decimal SpecialPatientDetailsID { get; set; }
        public string SpecialPatientType { get; set; }
        public Nullable<decimal> SpecialPatientID { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public string LevelFive { get; set; }
        public Nullable<int> FactorType { get; set; }
        public string FactTypeValue { get; set; }
        public Nullable<decimal> Charges { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public int ProviderID { get; set; }
        public int SOCVersionId { get; set; }
        public MstSOCLevelFive tblMstSOCLevelFive { get; set; }
        public ProviderSpecialPatient tblProviderSpecialPatient { get; set; }

        public List<ProviderBillPolBedTransfer> tblProviderBillPolBedTransfer { get; set; }
        public List<ProviderBedTransferMapping> tblProviderBedTransferMapping { get; set; }
    }

    public class ProviderBedTransferDetail
    {
        public ProviderBedTransferDetail()
        {
            this.tblProviderBedTransferMapping = new List<ProviderBedTransferMapping>();
        }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }
        public decimal BedTransferID { get; set; }
        public Nullable<decimal> BillingPolDetailsID { get; set; }
        public Nullable<bool> IsLowerToHigher { get; set; }
        public bool IsLowerToHigherNew { get; set; }
        public Nullable<bool> IsHigherToLower { get; set; }
        public bool IsHigherToLowerNew { get; set; }
        public Nullable<int> FromTransfer { get; set; }
        public Nullable<int> HToLFromTransfer { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public Nullable<int> TransferType { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public string ConfigType { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public MstSOCLevelFive tblMstSOCLevelFive { get; set; }
        public ProviderBillingPolDetail tblProviderBillingPolDetail { get; set; }
        public List<MasDTO> listDoaDot { get; set; }
        public List<MasDTO> listDot { get; set; }
        public List<ProviderBillPolBedTransfer> listBedTransferRoom { get; set; }
        public List<ProviderBillPolBedTransfer> listBedTransferIcu { get; set; }
        public List<ProviderBedTransferMapping> tblProviderBedTransferMapping { get; set; }
        public List<ProviderBedTransferMapping> L2HlevelFive { get; set; }
        public List<ProviderBedTransferMapping> H2LlevelFive { get; set; }
        public List<MasDTO> L2HlevelFiveValue { get; set; }
        public List<MasDTO> H2LlevelFiveValue { get; set; }
        public string RoomRank { get; set; }
        public string Text { get; set; }
        public string ConfigTypeNumber { get; set; }
        public string BillingPolRoomID { get; set; }
    }

    public class ProviderBillPolBedTransfer
    {
        public decimal BillingPolRoomID { get; set; }
        public Nullable<decimal> BillingPolDetailsID { get; set; }
        public Nullable<long> RoomType { get; set; }
        public string RoomRank { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<int> ConfigType { get; set; }
        public string ConfigTypeText { get; set; }
        public MstSOCLevelFive tblMstSOCLevelFive { get; set; }
        public string Text { get; set; }
        public string RoomTypeValue { get; set; }
        public ProviderBillingPolDetail tblProviderBillingPolDetail { get; set; }
    }

    public class ProviderBedTransferMapping
    {
        public decimal BedTransferMappingID { get; set; }
        public Nullable<decimal> BedTransferID { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public string FiveText { get; set; }
        public string UserName { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public MstSOCLevelFive tblMstSOCLevelFive { get; set; }
        public ProviderBedTransferDetail tblProviderBedTransferDetail { get; set; }
    }


    public class RegisterHistoryModel
    {

        public decimal GrvRequestHistoryID { get; set; }
        public string GrvRefCode { get; set; }
        public string RequestRemarks { get; set; }
        public string RequestFile { get; set; }
        public string Status { get; set; }
        public Nullable<System.DateTime> ModifiedDateTIme { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public decimal? ActivityProviderID { get; set; }
        public string ActivityStatename { get; set; }
        public string ActivityRemarks { get; set; }
        public string ActivityUsername { get; set; }
        public string DMSReferenceNumber { get; set; }
        public string IndexNumber { get; set; }
        //public Nullable<System.Guid> WorkFlowID { get; set; }
        //public WorkFlowTemp WorkFlowTemp { get; set; }
        // public RegisterRequestModel RegisterRequest { get; set; }

    }
    public class BillingCondition
    {

        public decimal BillingPolDetailsID { get; set; }
        public Nullable<decimal> BillingPolicyID { get; set; }
        public Nullable<bool> YesIsApplicable { get; set; }
        public Nullable<bool> NoIsApplicable { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public Nullable<int> FactorType { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<int> NoOfVisitAllowed { get; set; }
        public Nullable<int> FromWorkingHours { get; set; }
        public Nullable<int> ToWorkingHours { get; set; }
        public Nullable<bool> IsDaysConfig { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string ConfigType { get; set; }
        public int ProviderID { get; set; }
        public int SOCVersionID { get; set; }
        public List<ProviderBillingPolDetail> lstPolDetail { get; set; }
        public List<MasDTO> lstFactoryType { get; set; }
        public List<MasDTO> lstLev { get; set; }

    }
    public class BedTransferForSoc
    {
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<decimal> BillingpolRoomId { get; set; }
        public Nullable<decimal> BedTransferID { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<int> Countrow { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<decimal> BillingPolicyID { get; set; }
        public Nullable<decimal> BillingPolDetailsID { get; set; }
        public Nullable<bool> IsApplicable { get; set; }
        public Nullable<long> L2HlevelFiveID { get; set; }
        public Nullable<long> RoomCategoryRoomTypeID { get; set; }
        public Nullable<long> IcuCategoryRoomTypeID { get; set; }
        public string RoomType { get; set; }
        public string Rank { get; set; }
        public string RoomCategoryRoomRank { get; set; }
        public string IcuCategoryRoomRank { get; set; }
        public Nullable<long> H2LlevelFiveID { get; set; }
        public Nullable<long> Maproomsoclevel5ID { get; set; }
        public Nullable<long> MapICUsoclevel5ID { get; set; }
        public bool IsLowerToHigher { get; set; }
        public bool IsHigherToLower { get; set; }
        public Nullable<int> TransferType { get; set; }
        public List<int> L2HlevelFive { get; set; }
        public List<int> H2LlevelFive { get; set; }
        public Nullable<int> FromTransfer4L2H { get; set; }
        public Nullable<int> FromTransfer4H2L { get; set; }
        public List<MasDTO> listDoaDot { get; set; }
        public List<ProviderBillPolBedTransfer> listBedTransferRoom { get; set; }
        public List<ProviderBillPolBedTransfer> listBedTransferIcu { get; set; }
        public List<ProviderBedTransferDetail> listBedTransferdetailsRoom { get; set; }
        public List<ProviderBedTransferDetail> listBedTransferdetailsIcu { get; set; }
        public string ConfigType { get; set; }
        public Nullable<int> ConfigTypeId { get; set; }
    }
    public class HourlyGrid
    {

        public decimal BillingPolDetailsID { get; set; }
        public Nullable<decimal> BillingPolicyID { get; set; }
        public Nullable<bool> YesIsApplicable { get; set; }
        public Nullable<bool> NoIsApplicable { get; set; }
        public Nullable<long> LevelFiveID { get; set; }
        public Nullable<int> FactorType { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<int> NoOfVisitAllowed { get; set; }
        public Nullable<int> FromWorkingHours { get; set; }
        public Nullable<int> ToWorkingHours { get; set; }
        public Nullable<bool> IsDaysConfig { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string ConfigType { get; set; }
        public int ProviderID { get; set; }
        public int SOCVersionID { get; set; }
        public List<ProviderBillingPolDetail> lstPolDetail { get; set; }
        public List<MasDTO> lstFactoryType { get; set; }

    }
    public class CheckBoxList
    {
        public bool IsChecked { get; set; }
        public int ID { get; set; }
        public string Text { get; set; }
        public decimal? BillingPolNonWorkingID { get; set; }
    }
    public class NonWorkingDaysViewModel
    {
        public NonWorkingDaysViewModel()
        {
            objPolPublciHoliday = new List<ProviderBillingPolPublciHoliday>();
            objPolNonWorkingHrs = new ProviderBillingPolNonWorkingDay();
            objCheckBox = new List<CheckBoxList>();
        }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<decimal> SOCVersionID { get; set; }
        public Nullable<bool> IsApplicable { get; set; }
        public List<ProviderBillingPolPublciHoliday> objPolPublciHoliday { set; get; }
        public ProviderBillingPolNonWorkingDay objPolNonWorkingHrs { set; get; }
        public List<CheckBoxList> objCheckBox { set; get; }

    }
    public class BulkSOC
    {
        public string SrNo { get; set; }
        public string UploadedFileName { get; set; }
        public string UploadedDateTime { get; set; }
        public string ProcessedFileName { get; set; }
        public string ProcessedDateTime { get; set; }
        public string UserName { get; set; }
    }

    public class TDSVersion
    {
        public TDSVersion()
        {
            this.TDSDetails = new List<TDSDetail>();
        }

        public decimal TDSVersionID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public string VersionNumber { get; set; }
        public Nullable<System.DateTime> EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public string Remarks { get; set; }
        public string UploadedFilePath { get; set; }
        public string FileName { get; set; }
        public string DMSRefNo { get; set; }
        public Nullable<int> TDSType { get; set; }
        public string TDSDescription { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }

        public string ActionType { get; set; }

        public Providers Provider { get; set; }
        public virtual List<TDSDetail> TDSDetails { get; set; }
    }
    public class TDSVersionL
    {
        public TDSVersionL()
        {
            TDS = new List<TDSVersion>();
        }
        public List<TDSVersion> TDS { get; set; }
    }
    public class TDSDetail
    {
        public decimal TDSDetailsID { get; set; }
        public Nullable<decimal> TDSVersionID { get; set; }
        public Nullable<decimal> FromAmount { get; set; }
        public Nullable<decimal> ToAmount { get; set; }
        public Nullable<decimal> Tax { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }

        public TDSVersion tblTDSVersion { get; set; }
    }

    public class PartyCodeUpload
    {
        public string Insurance_Company { get; set; }
        public string Provider_Code { get; set; }
        public string Provider_Name { get; set; }
        public string Provider_Address { get; set; }
        public string Provider_State { get; set; }
        public string Provider_District { get; set; }
        public string Provider_City { get; set; }
        public string Provider_PinCode { get; set; }
        public string Party_Code { get; set; }
        public string Remarks { get; set; }
    }

    public class ProviderDeempanelment
    {
        public int ProviderDeempanelmentID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<System.DateTime> WatchlistedDateTime { get; set; }
        public string UserName { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> Isvalid { get; set; }
        public string Activity { get; set; }
    }

    public class AuditLogForSOCConfig
    {
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string Status { get; set; }
    }
    public class OrgTPADetail
    {
        public Nullable<decimal> OrganizationID { get; set; }
        public string OrganizationName { get; set; }
    }
    public class ProviderTPABankDetails
    {
        public int TPABankID { get; set; }
        public Nullable<decimal> TPAMAppingID { get; set; }
        public Nullable<decimal> ProviderID { get; set; }
        public Nullable<int> BankID { get; set; }
        public Nullable<decimal> AddressID { get; set; }
        public string BankAccNo { get; set; }
        public string IFSCCode { get; set; }
        public string PayeeName { get; set; }
        public string CheckLeafAttached { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string OrganizationName { get; set; }
        public string branchID { get; set; }
        public string Address { get; set; }

        public List<MasDTO> LstMstBaranchs { get; set; }

    }

    //extras
    public class WorkFlowTemp
    {
        public Guid Id { get; set; }
        public string Remarks { get; set; }
        public string StateName { get; set; }
        public string WorkflowName { get; set; }
    }
    public class WorkFlowTempL
    {
        public WorkFlowTempL()
        {
            FlowTemp = new List<WorkFlowTemp>();
        }
        public List<WorkFlowTemp> FlowTemp { get; set; }
    }
    public class MstCommonType
    {
        public string Code { get; set; }
        public int CommonTypesID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Description { get; set; }
        public bool? IsValid { get; set; }
        public string MasterType { get; set; }
        public string status { get; set; }

    }
    public class Address
    {
        public decimal AddressID { get; set; }
        public int AddressTypeId { get; set; }
        // [EntlibRequired]
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        // [EntlibRequired]
        public int? CityID { get; set; }
        public int? AreaID { get; set; }
        // [EntlibRequired]
        public int? DistrictID { get; set; }
        // [EntlibRequired]
        public int? StateID { get; set; }
        public int? Pincode { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? Status { get; set; }
        public decimal? SourceRowID { get; set; }
        public string CountryID { get; set; }
        public int? intCountryId { get; set; }//added int type for address details in Proposer
        public string NearestLandmark { get; set; }
        public string UserName { get; set; }


        public string StateValue { get; set; }
        public string DistrictValue { get; set; }
        public string CityValue { get; set; }
        public string CountryValue { get; set; }
        public string PinCodeValue { get; set; }

        public IEnumerable<MasDTO> LstAllStates { get; set; }
        public IEnumerable<MasDTO> LstAllCountries { get; set; }
        public IEnumerable<MasDTO> LstAllDistricts { get; set; }
        public IEnumerable<MasDTO> LstAllCities { get; set; }
        public IEnumerable<MasDTO> LstAllAreas { get; set; }
        public IEnumerable<MasDTO> LstAllPincode { get; set; }

        //public virtual ICollection<PolicyIssOfficeDetails> tblOrgOffices { get; set; }
        //public virtual ICollection<PolicyIssOfficeDetails> tblOrgOffices1 { get; set; }
    }
    public class CascadingDropdownModel
    {
        public string State { get; set; }
        public string District { get; set; }
        public string City { get; set; }
    }

    public class AllControl
    {
        public AllControl()
        {
            ProviderSectionDs = new ProviderSectionD();
            EnrollmentConfiguration = new EnrollmentConfiguration();
        }



        public decimal ControlId { get; set; }
        public string ControlType { get; set; }
        public string Property { get; set; }
        public string DisplayName { get; set; }
        public Nullable<int> Orders { get; set; }
        public string Property2 { get; set; }
        public string ControlType2 { get; set; }
        public string Class { get; set; }
        public string PageName { get; set; }
        public string MasterProperty { get; set; }
        public string Title { get; set; }
        public Nullable<decimal> StageId { get; set; }
        public Nullable<decimal> ParentId { get; set; }

        public EnrollmentConfiguration EnrollmentConfiguration { get; set; }
        public virtual ProviderSectionD ProviderSectionDs { get; set; }
    }
    public class EnrollmentConfiguration
    {
        public EnrollmentConfiguration()
        {
            AllControl = new List<AllControl>();
            ClaimConfiguration = new ClaimConfiguration();
        }
        public IEnumerable<MasDTO> LstOrganization { get; set; }
        public int OrganizationID { get; set; }
        public string ConfigurationTypeID { get; set; }
        public string FrequencyMode { get; set; }
        public string DataFormatID { get; set; }
        public string DigitizedMemberPhotographsPorvided { get; set; }
        public string UniqueReferenceIDForMember { get; set; }
        public string UHIDonhealthcard { get; set; }
        public string ReverseUpdateonEnrollmentRequired { get; set; }
        public string PhotoIDRequired { get; set; }
        public string StatusUpdateRequired { get; set; }
        public string Statuscarddispatch { get; set; }
        public string IDCardDispatchTo { get; set; }
        public string ReturnIDCardSent { get; set; }
        public ClaimConfiguration ClaimConfiguration { get; set; }
        public List<AllControl> AllControl { get; set; }
        public Guid? UserID { get; set; }
        public bool Falg { get; set; }

    }
    public class ClaimConfiguration
    {
        public ClaimConfiguration()
        {
            ClaimsAllControl = new List<AllControl>();
        }
        public string ClaimIntimation { get; set; }
        public string ClaimIntimationID { get; set; }
        public string ClaimAmountRevisionID { get; set; }
        public string ClaimStatusUpdateID { get; set; }

        public List<AllControl> ClaimsAllControl { get; set; }
    }

    public class ProviderInspection
    {
        public decimal ProviderInsepectionID { get; set; }
        public decimal ProviderID { get; set; }
        public decimal ProviderApplicationID { get; set; }
        public string ProviderRefNo { get; set; }
        public int? AuditTypeID { get; set; }

        // [EntlibRequired]
        public bool? IsVerified { get; set; }

        // [EntlibRequired]
        public string Remarks { get; set; }
        public string DocumentsAttached { get; set; }
        public int? CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public int? IsValid { get; set; }

        public string FileIndex { get; set; }
        public string DMSReferenceNumber { get; set; }
    }
    public class ProviderIT
    {
        public decimal ProviderITID { get; set; }

        public decimal ProviderID { get; set; }

        // [EntlibRequired]
        public bool? HospitalInfoMgtSystem { get; set; }

        public string HospitalInfoMgtSystemDescription { get; set; }

        // [EntlibRequired]
        public bool? InternetConnectivity { get; set; }

        //[EntlibRequired]
        public int? BillingSystemId { get; set; }

        //[EntlibRequired]
        public string PatientMedicialRecordsId { get; set; }

        // [EntlibRequired]
        public bool? CodingPracticeFollowed { get; set; }


        public int? CodingPracticeTypeId { get; set; }

        public string CodingPracticeOthersDetails { get; set; }


        public string NonMedicialRecordsId { get; set; }

        // [EntlibRequired]
        public bool? ConnectOnline_TPA { get; set; }

        // [EntlibRequired]
        public string ArchivingRecords { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public string UserName { get; set; }

        public bool? IsValid { get; set; }

        //  [EntlibRequired]
        public string BillingSystem { get; set; }

        // [EntlibRequired]
        public string PatientMedicialRecords { get; set; }

        public bool Physical { get; set; }
        public bool Digitalized { get; set; }
        public bool Computerized { get; set; }
        public bool Manual { get; set; }

        // [EntlibRequired]
        public string NonMedicialRecords { get; set; }

        public string CodingPracticeType { get; set; }

        public Providers Providers { get; set; }



        //Properties for Generating Template of provider
        public string InternetConnectivityValue { get; set; }
        public string HospitalInfoMgtSystemValue { get; set; }
        public string CodingPracticeFollowedValue { get; set; }
        public string ConnectOnline_TPAValue { get; set; }
    }

    public class ProviderEmpHistory
    {
        public int ProviderEmpHistoryID { get; set; }
        public int ProviderID { get; set; }
        public int CompanyTypeID { get; set; }

        public string TPAId { get; set; }
        public string PrivateInsurerId { get; set; }
        public string GovtSchemeId { get; set; }

        //[EntlibRequired]
        public string IsDepaneled_Blacklisted { get; set; }

        public string DepaneledDescription { get; set; }
        public string DeEmpaneledFile { get; set; }
        public string Deempanelledfilename { get; set; }
        public string DEempanelmentdatetime { get; set; }

        public DateTime? DepaneledDateTime { get; set; }

        public string UserName { get; set; }

        public bool? IsValid { get; set; }


    }
    public class RoleModel
    {
        public RoleModel()
        {
            roleApplication = new ApplicationModel();
            RoleList = new List<RoleModel>();
        }

        public System.Guid RoleId { get; set; }
        // [EntlibRequired(MessageTemplate = "Must select and application")]
        public System.Guid ApplicationId { get; set; }
        // [EntlibRequired(MessageTemplate = "Role Name cannot be null")]
        public string RoleName { get; set; }
        // [EntlibRequired(MessageTemplate = "Description cannot be null")]
        public string Description { get; set; }
        public string OrganizationName { get; set; }
        public string ApplicationName { get; set; }
        public Nullable<decimal> OrganizationID { get; set; }
        public Nullable<int> OrganizationTypeId { get; set; }
        public IEnumerable<MasDTO> LoadOrgType { get; set; }

        public virtual ApplicationModel roleApplication { get; set; }
        public IEnumerable<ApplicationMasterList> LoadApplication { get; set; }
        public List<RoleModel> RoleList { get; set; }
        //added for loading organizations
        public IEnumerable<MasDTO> LoadOrganisations { get; set; }
        public Nullable<System.Guid> ParentRoleId { get; set; }

    }
    public class RoleModelDTO
    {
        public RoleModelDTO()
        {
            RModel = new List<RoleModel>();
        }
        public List<RoleModel> RModel { get; set; }
    }
    public class ApplicationMasterList
    {
        public System.Guid ID { get; set; }
        public string Value { get; set; }
    }
    public class ApplicationModel
    {
        public System.Guid ApplicationId { get; set; }
        public string ApplicationName { get; set; }
    }

    public partial class InsertSectionE
    {

        public string result { get; set; }


    }
    public partial class InsertSectionEL
    {
        public InsertSectionEL()
        {
            SectionE = new List<InsertSectionE>();
        }
        public List<InsertSectionE> SectionE { get; set; }
    }
    public class EditOrgLevel
    {
        public EditOrgLevel()
        {
            LstLevel = new List<MasDTO>();
        }

        public int? LevelID { get; set; }
        public string LevelDefinition { get; set; }
        public string Level { get; set; }
        public List<MasDTO> LstLevel { get; set; }
    }
    public class OrgStructureModel
    {
        public decimal OrgStructureID { get; set; }
        public Nullable<decimal> OrganizationID { get; set; }
        public int LevelID { get; set; }
        public string LevelDefinition { get; set; }
        public Nullable<int> RepotrsToID { get; set; }
        public Nullable<decimal> ParentID { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public int OfficeLevelID { get; set; }


        public string ReportsToIDString { get; set; }

        public List<MasDTO> reportsToList { get; set; }

        public List<OrgStructureModel> orgStructList { get; set; }
        public List<MasDTO> LstLevel { get; set; }
        public string Level { get; set; }
    }
    public class ContactDetailsList
    {
        public ContactDetailsList()
        {
        }
        public int number { get; set; }
        public string MailContact { get; set; }
        public string OfficeContactIDs { get; set; }
        public string ContactTypeIDs { get; set; }
        public decimal OrganizationID { get; set; }
        public int Slno { get; set; }
        public string ContactType { get; set; }
        public decimal OfficeContactID { get; set; }
        public decimal SPOCDetailID { get; set; }
        public Nullable<int> ContactTypeID { get; set; }
        public string Value { get; set; }
        public Nullable<bool> IsPrimary { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public int PhoneContactTypeID { get; set; }
        public int EmailIdContactTypeID { get; set; }
        public int MobileContactTypeID { get; set; }
    }
    public class OrganisationOfficeSpocDetail
    {
        public OrganisationOfficeSpocDetail()
        {
            contactdetailslist = new List<ContactDetailsList>();
            //SpocAddress = new AddressModel();
            //spoccontacts = new OrganisationOfficeSpocContact();
        }

        public List<string> spocMobileNoLst { get; set; }
        //public OrganisationOfficeSpocContact spoccontacts { get; set; }
        public decimal SPOCDetailID { get; set; }
        public Nullable<decimal> OrgOfficeID { get; set; }
        public string Name { get; set; }
        public Nullable<decimal> AdderssID { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<decimal> OrganizationID { get; set; }
        public string OrganizationName { get; set; }
        public string OrgOrOffice { get; set; }
        //=======sagar
        public Nullable<bool> UpdateOffice { get; set; }

        public string PhoneNo { get; set; }
        public string EmailId { get; set; }
        public string Mobile { get; set; }
        public string Designation { get; set; }
        public List<OrganisationOfficeSpocContact> SpocPhoneContacts { get; set; }
        public List<OrganisationOfficeSpocContact> SpocEmailContacts { get; set; }
        public List<OrganisationOfficeSpocContact> SpocMobileContacts { get; set; }
        public virtual AddressModel SpocAddress { get; set; }
        public virtual AddressModel tblAddress { get; set; }

        public string SearchData { get; set; }
        public string AddressAvailable { get; set; }
        public List<ContactDetailsList> contactdetailslist { get; set; }
        public string success { get; set; }
    }
    public class AddressModel
    {

        public string Prefix { get; set; }

        public decimal AddressID { get; set; }


        public Nullable<int> CountryID { get; set; }
        public Nullable<int> StateID { get; set; }
        public Nullable<int> DistrictID { get; set; }
        public Nullable<int> CityID { get; set; }
        public Nullable<int> AreaID { get; set; }


        public string Landmarks { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string Address3 { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string PinCode { get; set; }

        public IEnumerable<MasDTO> LoadAllCountries { get; set; }
        public IEnumerable<MasDTO> LoadAllStates { get; set; }
        public IEnumerable<MasDTO> LoadAllDistricts { get; set; }
        public IEnumerable<MasDTO> LoadAllCities { get; set; }
        public IEnumerable<MasDTO> LoadAllAreas { get; set; }
        public string OrgType { get; set; }
        public string Type { get; set; }
    }
    public class Spocdetails
    {
        public Spocdetails()
        {
            ContactDetailsList = new List<ContactDetailsList>();
        }
        public decimal SPOCDetailID { get; set; }
        public string Name { get; set; }


        public string Prefix { get; set; }
        public decimal AddressID { get; set; }
        public Nullable<int> CountryID { get; set; }
        public Nullable<int> StateID { get; set; }
        public Nullable<int> DistrictID { get; set; }
        public Nullable<int> CityID { get; set; }
        public Nullable<int> AreaID { get; set; }

        public string Landmarks { get; set; }
        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string Address3 { get; set; }
        public string PinCode { get; set; }

        public IEnumerable<MasDTO> LoadAllCountries { get; set; }
        public IEnumerable<MasDTO> LoadAllStates { get; set; }
        public IEnumerable<MasDTO> LoadAllDistricts { get; set; }
        public IEnumerable<MasDTO> LoadAllCities { get; set; }
        public IEnumerable<MasDTO> LoadAllAreas { get; set; }
        public List<ContactDetailsList> ContactDetailsList { get; set; }
    }
    public class OrganisationOfficeSpocContact
    {
        public decimal OfficeContactID { get; set; }
        public decimal SPOCDetailID { get; set; }
        public Nullable<int> ContactTypeID { get; set; }
        public string Value { get; set; }
        public Nullable<bool> IsPrimary { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }


        public string ContactType { get; set; }
    }
    public class TDSVersionDetail
    {
        public TDSVersionDetail()
        {
            this.TDSDetails = new List<OrgTDSDetail>();
        }

        public decimal TDSVersionID { get; set; }
        public Nullable<decimal> OrganizationID { get; set; }
        public string VersionNumber { get; set; }
        public Nullable<System.DateTime> EffectiveFrom { get; set; }
        public Nullable<System.DateTime> EffectiveTo { get; set; }
        public string Remarks { get; set; }
        public string UploadedFilePath { get; set; }
        public string FileName { get; set; }
        public string DMSRefNo { get; set; }
        public Nullable<int> TDSType { get; set; }
        public string TDSDescription { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }

        // public Providers Provider { get; set; }
        public virtual List<OrgTDSDetail> TDSDetails { get; set; }
    }
    public class OrgTDSDetail
    {
        public decimal TDSDetailsID { get; set; }
        public Nullable<decimal> TDSVersionID { get; set; }
        public Nullable<decimal> FromAmount { get; set; }
        public Nullable<decimal> ToAmount { get; set; }
        public Nullable<decimal> Tax { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public string UserName { get; set; }

        public TDSVersionDetail tblTDSVersion { get; set; }
    }
    public class TDSAmoumtBased
    {
        public decimal? FromAmount { get; set; }
        public decimal? ToAmount { get; set; }
        public decimal? Tax { get; set; }
    }
    public class MstInsuranceCompanyModel
    {
        public int InsuranceCompID { get; set; }
        public string InsuranceCompCode { get; set; }
        public string InsuranceCompName { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public bool IsValid { get; set; }
        public string status { get; set; }
        public string InsuranceCompType { get; set; }
        public string Prefix { get; set; }

    }
    public class MasterCodeListItem
    {
        public string ID { get; set; }
        public string Value { get; set; }
    }
    public class OrganisationModel
    {

        public OrganisationModel()
        {
            tblAddress = new AddressModel();
            tblAddress1 = new AddressModel();
            tblAddress2 = new AddressModel();
            tblAddress3 = new AddressModel();
            editorglevel = new EditOrgLevel();
            tblOrgStructures = new List<OrgStructureModel>();
            OrganisationOfficeSpoc = new OrganisationOfficeSpocDetail();
            spocdetails = new Spocdetails();
            contactdetailslist = new List<ContactDetailsList>();
            //250417
            LstTDSVersion = new List<TDSVersionDetail>();

            tdsamountbased = new List<TDSAmoumtBased>();
        }
        public List<TDSAmoumtBased> tdsamountbased { get; set; }
        //250417
        public List<TDSVersionDetail> LstTDSVersion { get; set; }
        public int Count { get; set; }
        public Nullable<decimal> BankID { get; set; }
        public IEnumerable<MasDTO> LstBankName { get; set; }
        public IEnumerable<MasDTO> lstBranch { get; set; }
        public Nullable<int> BankBranchID { get; set; }
        public string BankAddress { get; set; }
        public string IFSC_Code { get; set; }
        public string PayeeName { get; set; }
        public string AccountNumber { get; set; }
        public string OrgTypeDescription { get; set; }

        //tblOrgStructures
        public EditOrgLevel editorglevel { get; set; }
        public Spocdetails spocdetails { get; set; }
        public List<ContactDetailsList> contactdetailslist { get; set; }
        public decimal OrganizationID { get; set; }
        //[EntlibRequired(MessageTemplate = "Required")]
        public Nullable<int> Org_CategoryID { get; set; }

        public int ConfigurationTypeID { get; set; }
        public Nullable<int> OtherConfigureID { get; set; }
        //[EntlibRequired(MessageTemplate = "Required")]
        public Nullable<int> Org_TypeID { get; set; }
        // [EntlibRequired(MessageTemplate = "Required")]
        public string Org_Name { get; set; }
        public string OrgIns_Name { get; set; }
        public Nullable<decimal> RegisteredAddresID { get; set; }
        public Nullable<bool> IsRegisteredAddressSame { get; set; }
        public Nullable<decimal> CorporateAddressID { get; set; }
        public Nullable<int> MailingAddressReferenceID { get; set; }
        public string Org_Type { get; set; }
        public bool IsMailingAddressSameAs { get; set; }
        public Nullable<decimal> MailingAddressID { get; set; }
        public byte[] Org_Logo { get; set; }

        public string Org_LogoStr { get; set; }
        //  public HttpPostedFileBase File { get; set; }

        public string Org_Website { get; set; }
        public string Org_PhoneNO { get; set; }
        public string Org_FaxNO { get; set; }
        public Nullable<int> Org_Levels { get; set; }

        public string Regno { get; set; }
        public string Reg_Authority { get; set; }

        public string strRegDate { get; set; }

        public Nullable<System.DateTime> Reg_Date { get; set; }
        public string Reg_no_st { get; set; }
        public string PANno { get; set; }
        public string TANno { get; set; }
        //[EntlibRequired(MessageTemplate = "Required")]
        public string SPOC_Name { get; set; }
        public Nullable<decimal> SPOC_AdderssID { get; set; }
        //[EntlibRequired(MessageTemplate = "Required")]
        public string SPOC_Phoneno { get; set; }
        //[EntlibRequired(MessageTemplate = "Required")]
        public string SPOC_EmailId { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> CreatedDateTime { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<bool> IsTDSApp { get; set; }

        public string ConfigTypeRadio { get; set; }
        public string MailingAddressSameRadio { get; set; }

        public string Code { get; set; }

        public string CINNo { get; set; }
        public string PartyCode { get; set; }

        public virtual AddressModel tblAddress { get; set; }
        public virtual AddressModel tblAddress1 { get; set; }
        public virtual AddressModel tblAddress2 { get; set; }
        public virtual AddressModel tblAddress3 { get; set; }
        public virtual CommonTypeModel tblMstCommonType { get; set; }
        public virtual CommonTypeModel tblMstCommonType1 { get; set; }
        public virtual CommonTypeModel tblMstCommonType2 { get; set; }
        public string InsComp { get; set; }
        public IEnumerable<MasDTO> LoadOrgCategory { get; set; }
        public IEnumerable<MasDTO> LoadOrgType { get; set; }
        public IEnumerable<MstInsuranceCompanyModel> LoadInsCompany { get; set; }
        public IEnumerable<MasterCodeListItem> LoadMstInsuranceComp { get; set; }
        public List<int> LoadLevels { get; set; }

        public IEnumerable<MasDTO> LoadOrgOffices { get; set; }
        public string TDSApplTypeValue { get; set; }
        public string TDSTypeDescription { get; set; }
        public string DataAvailable { get; set; }
        public string DataExist { get; set; }
        public string AddressAvailable { get; set; }
        public string InsuranceCompanyExists { get; set; }

        public string DMSRefNo { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }

        //public List<int> LoadNumberOfLevels()
        //{
        //    List<int> objList = new List<int>();
        //    objList = Enumerable.Range(1, 10).ToList();
        //    return objList;
        //}

        //public List<int> LoadNumberOfLevelsWhileEdit(int PreviousLevels)
        //{
        //    List<int> objList = new List<int>();
        //    Int16 StartingValue = Convert.ToInt16(PreviousLevels);
        //    objList = Enumerable.Range(PreviousLevels, 10).ToList();
        //    return objList;
        //}

        public List<OrgStructureModel> tblOrgStructures { get; set; }
        /// <summary>
        /// Prroperty for SPOC List
        /// </summary>
        public OrganisationOfficeSpocDetail OrganisationOfficeSpoc { get; set; }
        public List<OrganisationOfficeSpocDetail> OrganisationOfficeSpocs { get; set; }


        public string SearchType { get; set; }

        public OrgAuditLog OrgAuditLogDetails { get; set; }
        public List<OrgAuditLog> OrgAuditLogDetailsLst { get; set; }
       
        public List<OrgBankDetails> OrgBankList { get; set; }

    }
    public class OrgAuditLog
    {
        public decimal OrgAuditId { get; set; }
        public decimal OrganizationId { get; set; }
        public string UserName { get; set; }
        public Nullable<System.DateTime> ModifiedDateTime { get; set; }
        public string ModifiedRemarks { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public string Status { get; set; }

    }
    public class OrgBankDetails
    {
        public string Status { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string Remarks { get; set; }
        public string Username { get; set; }


    }
    public partial class CommonTypeModel
    {
        public CommonTypeModel()
        {
            this.tblMstCommonType = new HashSet<OrganisationModel>();
        }

        public int CommonTypesID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string MasterType { get; set; }
        public Nullable<bool> IsValid { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }

        public virtual ICollection<OrganisationModel> tblMstCommonType { get; set; }


        //added additional
        public decimal SelectedPlanID { get; set; }

    }







    public partial class ProviderDeEmpanelment
    {
        public string HospitalID { get; set; }
        public string ProviderName { get; set; }
        public string DateOfRequest { get; set; }
        public string RequestedBy { get; set; }
        public string Status { get; set; }
    }
    public partial class ProviderDeEmpanelmentL
    {
        public ProviderDeEmpanelmentL()
        {
            ProvDeEmp = new List<ProviderDeEmpanelment>();
        }
        public List<ProviderDeEmpanelment> ProvDeEmp { get; set; }
    }

    public partial class VoluntaryTermination
    {
        public string ProviderStatus { get; set; }
        public string ProviderName { get; set; }
        public string User { get; set; }
        public string ProviderID { get; set; }
        public string HospitalID { get; set; }
        public string StatusID { get; set; }
        public string CreatedDateTime { get; set; }
        public string WorkItemNo { get; set; }
    }
    public partial class VoluntaryTerminationL
    {
        public VoluntaryTerminationL()
        {
            VolTerm = new List<VoluntaryTermination>();
        }
        public List<VoluntaryTermination> VolTerm { get; set; }
    }

    public partial class ClaimTaskGrid
    {
        public bool Flag { get; set; }
        public string ClaimNo { get; set; }
        public string Status { get; set; }
        public string TaskType { get; set; }
        public string RequestedDate { get; set; }
        public string ModifiedDate { get; set; }
        public string RoleName { get; set; }

    }
    public partial class ClaimTaskGridL
    {
        public ClaimTaskGridL()
        {
            ClaimTask = new List<ClaimTaskGrid>();
        }
        public List<ClaimTaskGrid> ClaimTask { get; set; }
    }



    public partial class GetTPAProviderSecB
    {
        public string ID { get; set; }
        public string Value { get; set; }
    }
    public partial class GetTPAProviderSecBL
    {
        public GetTPAProviderSecBL()
        {
            TPAProvSecB = new List<GetTPAProviderSecB>();
        }
        public List<GetTPAProviderSecB> TPAProvSecB { get; set; }
    }



    public partial class InsertSectionB
    {
        public int count { get; set; }
        public string result { get; set; }
        // public Providers ObjProviders { get; set; }
    }
    public partial class InsertSectionBL
    {
        public InsertSectionBL()
        {
            SecB = new List<InsertSectionB>();
        }
        public List<InsertSectionB> SecB { get; set; }
    }


    public partial class ProviderEmpanelment
    {
        public string ProviderRefNo { get; set; }
        public string Type { get; set; }
        public string GuestRole { get; set; }
        public string providerguestid { get; set; }
        public string ReqType { get; set; }
        public string WorkItemNo { get; set; }
        public string SearchType { get; set; }
    }
    public partial class ProviderEmpanelmentL
    {
        public ProviderEmpanelmentL()
        {
            ProvEmpanel = new List<ProviderEmpanelment>();
        }
        public List<ProviderEmpanelment> ProvEmpanel { get; set; }
    }

    public partial class SaveEmpanelmentDetails
    {

        public int Count { get; set; }
        public string result { get; set; }
        public Providers ObjProviders { get; set; }
    }
    public partial class SaveEmpanelmentDetailsL
    {
        public SaveEmpanelmentDetailsL()
        {
            SaveEmpanel = new List<SaveEmpanelmentDetails>();
        }
        public List<SaveEmpanelmentDetails> SaveEmpanel { get; set; }
    }



    public partial class sectionFEmpanelment
    {
        public int count { get; set; }
        public string result { get; set; }
    }
    public partial class sectionFEmpanelmentL
    {
        public sectionFEmpanelmentL()
        {
            SecF = new List<sectionFEmpanelment>();
        }
        public List<sectionFEmpanelment> SecF { get; set; }
    }


    public partial class InsertSectionH
    {


        public string result { get; set; }
    }


    public partial class ReferenceID
    {
        //public string ProviderReferenceNo { get; set; }
        public Providers ObjProviders { get; set; }
        public int count { get; set; }
        public string result { get; set; }
        //public string CreatedBy_Role { get; set; }
    }
    public partial class ReferenceIDL
    {
        public ReferenceIDL()
        {
            RefID = new List<ReferenceID>();
        }
        public List<ReferenceID> RefID { get; set; }
    }
    public partial class SectionWiseInspection
    {
        public Providers ObjProviders { get; set; }
        public ProviderInspection ProviderInspections { get; set; }
    }
    public partial class SectionWiseInspectionL
    {
        public SectionWiseInspectionL()
        {
            SecIns = new List<SectionWiseInspection>();
        }
        public List<SectionWiseInspection> SecIns { get; set; }
    }

    public partial class InspectionDetailsByAllSections
    {
        public Providers ObjProviders { get; set; }
        public int count { get; set; }

    }
    public partial class InspectionDetailsByAllSectionsL
    {
        public InspectionDetailsByAllSectionsL()
        {
            AllSec = new List<InspectionDetailsByAllSections>();
        }
        public List<InspectionDetailsByAllSections> AllSec { get; set; }
    }

    public partial class ApplicationScrutiny
    {
        public Providers ObjProviders { get; set; }
        public WorkFlowTemp workFlowTemp { get; set; }
        public int count { get; set; }
    }
    public partial class ApplicationScrutinyL
    {
        public ApplicationScrutinyL()
        {
            Scrunity = new List<ApplicationScrutiny>();
        }
        public List<ApplicationScrutiny> Scrunity { get; set; }
    }
    public partial class PendingPhysicalVerification
    {
        public Providers ObjProviders { get; set; }
        public WorkFlowTemp workFlowTemp { get; set; }
        public int count { get; set; }
    }
    public partial class PendingPhysicalVerificationL
    {
        public PendingPhysicalVerificationL()
        {
            PhysicalVer = new List<PendingPhysicalVerification>();
        }
        public List<PendingPhysicalVerification> PhysicalVer { get; set; }
    }
    public partial class LoadProviderDashBoardsForPortalRenewal
    {
        public string ApplicationID { get; set; }
        public string ProviderName { get; set; }
        public string DateOfRequest { get; set; }
        public string Status { get; set; }
        public string User { get; set; }
        public string StatusID { get; set; }
        public string CreatedDateTime { get; set; }
        public string ProviderStatus { get; set; }
    }
    public partial class LoadProviderDashBoardsForPortalRenewalL
    {
        public LoadProviderDashBoardsForPortalRenewalL()
        {
            LoadRenewal = new List<LoadProviderDashBoardsForPortalRenewal>();
        }
        public List<LoadProviderDashBoardsForPortalRenewal> LoadRenewal { get; set; }
    }
    //public partial class DEOUserGridData
    //{
    //    public DEOOneGridModel GridModel { get; set; }
    //}
    public partial class UploadHomeReport
    {
        public string fileName { get; set; }
        public string filePath { get; set; }
    }
    public partial class UploadHomeReportL
    {
        public UploadHomeReportL()
        {
            Upload = new List<UploadHomeReport>();
        }
        public List<UploadHomeReport> Upload { get; set; }
    }

    public partial class CheckProviderNameExists
    {
        public bool ProviderName { get; set; }
        public string filepath { get; set; }
        public string filename { get; set; }
    }
    public partial class CheckProviderNameExistsL
    {
        public CheckProviderNameExistsL()
        {
            CheckProviderExist = new List<CheckProviderNameExists>();
        }
        public List<CheckProviderNameExists> CheckProviderExist { get; set; }
    }

    public partial class SearchModelL
    {
        public SearchModelL()
        {
            SGrid = new List<SearchModel>();
        }
        public List<SearchModel> SGrid { get; set; }
    }
    public partial class validateRenewalConstraints
    {
        public int msg { get; set; }
        public int ProviderId { get; set; }
        public string result { get; set; }
    }
    public partial class validateRenewalConstraintsL
    {
        public validateRenewalConstraintsL()
        {
            valRenewal = new List<validateRenewalConstraints>();
        }
        public List<validateRenewalConstraints> valRenewal { get; set; }
    }
    public partial class GetProviderName
    {
        public string ProviderName { get; set; }
    }
    public partial class GetProviderNameL
    {
        public GetProviderNameL()
        {
            ProName = new List<GetProviderName>();
        }
        public List<GetProviderName> ProName { get; set; }
    }
    public partial class GetDistrictsByState
    {
        public string DistrictName { get; set; }
        public int DistrictId { get; set; }
    }
    public partial class GetDistrictsByStateL
    {
        public GetDistrictsByStateL()
        {
            DistByState = new List<GetDistrictsByState>();
        }
        public List<GetDistrictsByState> DistByState { get; set; }
    }
    public partial class GetCitiesByDistrict
    {
        public int CityId { get; set; }
        public string CityName { get; set; }

    }
    public partial class GetCitiesByDistrictL
    {
        public GetCitiesByDistrictL()
        {
            CityByDist = new List<GetCitiesByDistrict>();
        }
        public List<GetCitiesByDistrict> CityByDist { get; set; }
    }


    public partial class GetEmpanelmentDocket
    {
        public ProviderDocketDetails EmpanelmentDocket { get; set; }
    }

    public partial class GetLoadDocketsNextPage
    {
        public ProviderDocketDetails LoadDocket { get; set; }
    }

    //string PN
    public partial class GetProviderNameSmartSearch
    {
        public string ProviderName { get; set; }
    }
    public partial class GetProviderNameSmartSearchL
    {
        public GetProviderNameSmartSearchL()
        {
            SmartSearch = new List<GetProviderNameSmartSearch>();
        }
        public List<GetProviderNameSmartSearch> SmartSearch { get; set; }
    }

    public partial class NonNetworkHospitals
    {
        public string ProviderName { get; set; }
    }
    public partial class NonNetworkHospitalsL
    {
        public NonNetworkHospitalsL()
        {
            SmartSearch = new List<NonNetworkHospitals>();
        }
        public List<NonNetworkHospitals> SmartSearch { get; set; }
    }

    //public partial class LoadWelcomeGridNextPage:ResponseStatus
    //{
    //    public ProviderWelcomeKit objProviderWelcomeKit { get; set; }
    //}
    //public partial class LoadWelcomeGridNextPageL
    //{
    //    public LoadWelcomeGridNextPageL()
    //    {
    //        Welcome = new List<LoadWelcomeGridNextPage>();
    //    }
    //    public List<LoadWelcomeGridNextPage> Welcome { get; set; }
    //}

    public partial class NonNetworkHospitalRegistration
    {

        public Providers ObjProviders { get; set; }
    }
    public partial class NonNetworkHospitalRegistrationL
    {
        public NonNetworkHospitalRegistrationL()
        {
            NonNetwork = new List<NonNetworkHospitalRegistration>();
        }
        public List<NonNetworkHospitalRegistration> NonNetwork { get; set; }
    }

    public partial class DuplicateExistByState
    {
        public bool ProviderName { get; set; }
    }
    public partial class DuplicateExistByStateL
    {
        public DuplicateExistByStateL()
        {
            CheckProviderExist = new List<DuplicateExistByState>();
        }
        public List<DuplicateExistByState> CheckProviderExist { get; set; }
    }

    public partial class IsProviderGroupExist
    {
        public bool ProviderName { get; set; }
    }
    public partial class IsProviderGroupExistL
    {
        public IsProviderGroupExistL()
        {
            CheckProviderExist = new List<IsProviderGroupExist>();
        }
        public List<IsProviderGroupExist> CheckProviderExist { get; set; }
    }
    public partial class IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeID
    {
        public bool ProviderName { get; set; }
    }
    public partial class IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeIDL
    {
        public IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeIDL()
        {
            CheckProviderExist = new List<IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeID>();
        }
        public List<IsProviderDuplicateExistByStateIdDistrictIDAreaIDPinCodeID> CheckProviderExist { get; set; }
    }

    public partial class IsIIBCodeExist
    {
        public bool ProviderName { get; set; }
    }
    public partial class IsIIBCodeExistL
    {
        public IsIIBCodeExistL()
        {
            CheckProviderExist = new List<IsIIBCodeExist>();
        }
        public List<IsIIBCodeExist> CheckProviderExist { get; set; }
    }

    //IsProviderPartyCodeExist
    public partial class IsProviderPartyCodeExist
    {
        public bool ProviderName { get; set; }
    }
    public partial class IsProviderPartyCodeExistL
    {
        public IsProviderPartyCodeExistL()
        {
            CheckProviderExist = new List<IsProviderPartyCodeExist>();
        }
        public List<IsProviderPartyCodeExist> CheckProviderExist { get; set; }
    }

    public partial class GetPhysicalVerificationReport
    {
        public bool ProviderName { get; set; }
    }
    public partial class GetPhysicalVerificationReportL
    {
        public GetPhysicalVerificationReportL()
        {
            CheckProviderExist = new List<GetPhysicalVerificationReport>();
        }
        public List<GetPhysicalVerificationReport> CheckProviderExist { get; set; }
    }

    public partial class GetGenerateMOU
    {
        public bool ProviderName { get; set; }
    }
    public partial class GetGenerateMOUL
    {
        public GetGenerateMOUL()
        {
            CheckProviderExist = new List<GetGenerateMOU>();
        }
        public List<GetGenerateMOU> CheckProviderExist { get; set; }
    }

    public partial class GetMailSendToProviderForMOU
    {
        public bool ProviderName { get; set; }
    }
    public partial class GetMailSendToProviderForMOUL
    {
        public GetMailSendToProviderForMOUL()
        {
            CheckProviderExist = new List<GetMailSendToProviderForMOU>();
        }
        public List<GetMailSendToProviderForMOU> CheckProviderExist { get; set; }
    }

    public partial class GetPendingMOU
    {
        public bool ProviderName { get; set; }
    }
    public partial class GetPendingMOUL
    {
        public GetPendingMOUL()
        {
            CheckProviderExist = new List<GetPendingMOU>();
        }
        public List<GetPendingMOU> CheckProviderExist { get; set; }
    }

    public class Provider1
    {
        public Provider1()
        {
            Providerobj = new List<Providers>();
        }
        public List<Providers> Providerobj { get; set; }
    }



    public class BulkSOC1
    {
        public BulkSOC1()
        {
            BulkSOCobj = new List<BulkSOC>();
        }
        public List<BulkSOC> BulkSOCobj { get; set; }
    }

    public class ProviderWelcomeKit1
    {
        public ProviderWelcomeKit1()
        {
            ProviderWelcomeKit1Obj = new List<ProviderWelcomeKit>();
        }
        public List<ProviderWelcomeKit> ProviderWelcomeKit1Obj { get; set; }
    }

    public class WCkitGeneration
    {
        public string count { get; set; }
    }
    public class WCkitGeneration1
    {
        public WCkitGeneration1()
        {
            WCkitGeneration1Obj = new List<WCkitGeneration>();
        }
        public List<WCkitGeneration> WCkitGeneration1Obj { get; set; }
    }

    public class GradeByCategoryandscore
    {
        public string grade { get; set; }
    }
    public class GradeByCategoryandscore1
    {
        public GradeByCategoryandscore1()
        {
            WCkitGeneration1Obj = new List<GradeByCategoryandscore>();
        }
        public List<GradeByCategoryandscore> WCkitGeneration1Obj { get; set; }
    }

    public partial class GetOfficeId
    {
        public decimal orgid { get; set; }
    }
    public partial class GetOfficeIdL
    {
        public GetOfficeIdL()
        {
            OfficeIdObj = new List<GetOfficeId>();
        }
        public List<GetOfficeId> OfficeIdObj { get; set; }
    }


}
