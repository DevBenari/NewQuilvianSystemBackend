using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.BloodBankManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.HemodialysisManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.RehabilitationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Request.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Vendor.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalCheckupManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.OpticalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.NurseViewManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Cashier.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.PettyCash.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.BillingIntake.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.CashManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Collection.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.PettyCash.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.PatientRefund.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.Configuration.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.EventType.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.PostingRule.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Reconciliation.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.RecurringJournal.Models;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Movement.Models;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.PhysicalInventory.Models;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Models;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.EmployeeRelation.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Performance.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.TravelAndExpense.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OvertimeManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Models;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.ExpenseManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.NutritionManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
#pragma warning disable CS8618 // DbSet properties are initialized by Entity Framework Core.

namespace QuilvianSystemBackend.Repositories
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        #region GLOBAL
        public DbSet<SysAppVersion> SysAppVersions { get; set; }
        public DbSet<SysAppVersionBuild> SysAppVersionBuilds { get; set; }
        public DbSet<SysApplicationModule> SysApplicationModules { get; set; }
        public DbSet<SysControllerAccess> SysControllerAccesses { get; set; }
        public DbSet<SysActionAccess> SysActionAccesses { get; set; }
        public DbSet<SysAccessPolicy> SysAccessPolicies { get; set; }

        public DbSet<ApplicationUserFingerprintCredential> ApplicationUserFingerprintCredentials { get; set; }
        public DbSet<ApplicationUserOrganization> ApplicationUserOrganizations { get; set; }

        public DbSet<MstKioskDevice> MstKioskDevices { get; set; }
        public DbSet<MstIdentityScannerProfile> MstIdentityScannerProfiles { get; set; }

        public DbSet<MstCountry> MstCountries { get; set; }
        public DbSet<MstProvince> MstProvinces { get; set; }
        public DbSet<MstCity> MstCities { get; set; }
        public DbSet<MstDistrict> MstDistricts { get; set; }
        public DbSet<MstPostalCode> MstPostalCodes { get; set; }
        public DbSet<MstBank> MstBanks { get; set; }

        public DbSet<MstNurseStationCluster> MstNurseStationClusters { get; set; }
        public DbSet<MstNurseStationClusterClinic> MstNurseStationClusterClinics { get; set; }
        public DbSet<MstNurseStationClusterStaff> MstNurseStationClusterStaffs { get; set; }
        public DbSet<MstQueueDisplayDevice> MstQueueDisplayDevices { get; set; }

        public DbSet<MstQueueVoiceProfile> MstQueueVoiceProfiles { get; set; }
        #endregion GLOBAL

        #region CORPORATE

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - ORGANIZATION
        public DbSet<MstLegalEntity> MstLegalEntities { get; set; }
        public DbSet<MstHospitalSite> MstHospitalSites { get; set; }
        public DbSet<MstOrganizationUnit> MstOrganizationUnits { get; set; }
        public DbSet<MstDepartment> MstDepartments { get; set; }
        public DbSet<MstPosition> MstPositions { get; set; }
        public DbSet<MstJobFamily> MstJobFamilies { get; set; }
        public DbSet<MstJobLevel> MstJobLevels { get; set; }
        public DbSet<MstEmployeeGrade> MstEmployeeGrades { get; set; }
        public DbSet<MstCostCenter> MstCostCenters { get; set; }
        public DbSet<MstWorkLocation> MstWorkLocations { get; set; }
        public DbSet<MstJobDescription> MstJobDescriptions { get; set; }
        public DbSet<MstJobDescriptionItem> MstJobDescriptionItems { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - ORGANIZATION

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - WORKFORCE
        public DbSet<MstWorkforceProfile> MstWorkforceProfiles { get; set; }
        public DbSet<MstEmployee> MstEmployees { get; set; }
        public DbSet<MstDoctor> MstDoctors { get; set; }
        public DbSet<MstExternalUser> MstExternalUsers { get; set; }
        public DbSet<MstWorkforceType> MstWorkforceTypes { get; set; }
        public DbSet<MstEmployeeCategory> MstEmployeeCategories { get; set; }
        public DbSet<MstEmploymentType> MstEmploymentTypes { get; set; }
        public DbSet<MstEmploymentStatus> MstEmploymentStatuses { get; set; }
        public DbSet<MstContractType> MstContractTypes { get; set; }
        public DbSet<MstWorkerSource> MstWorkerSources { get; set; }
        public DbSet<MstTerminationReason> MstTerminationReasons { get; set; }
        public DbSet<MstTransferReason> MstTransferReasons { get; set; }
        public DbSet<MstPromotionReason> MstPromotionReasons { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - WORKFORCE

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - ATTENDANCE AND SCHEDULE
        public DbSet<MstWorkSchedule> MstWorkSchedules { get; set; }
        public DbSet<MstShift> MstShifts { get; set; }
        public DbSet<MstShiftGroup> MstShiftGroups { get; set; }
        public DbSet<MstShiftPattern> MstShiftPatterns { get; set; }
        public DbSet<MstWorkCalendar> MstWorkCalendars { get; set; }
        public DbSet<MstHoliday> MstHolidays { get; set; }
        public DbSet<MstAttendanceDevice> MstAttendanceDevices { get; set; }
        public DbSet<MstAttendanceLocation> MstAttendanceLocations { get; set; }
        public DbSet<MstAttendancePolicy> MstAttendancePolicies { get; set; }
        public DbSet<MstGracePeriodPolicy> MstGracePeriodPolicies { get; set; }
        public DbSet<MstRosterPolicy> MstRosterPolicies { get; set; }
        public DbSet<MstMinimumRestPolicy> MstMinimumRestPolicies { get; set; }
        public DbSet<MstOnCallType> MstOnCallTypes { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - ATTENDANCE AND SCHEDULE

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - LEAVE AND OVERTIME
        public DbSet<MstLeaveType> MstLeaveTypes { get; set; }
        public DbSet<MstLeavePolicy> MstLeavePolicies { get; set; }
        public DbSet<MstLeaveEntitlementPolicy> MstLeaveEntitlementPolicies { get; set; }
        public DbSet<MstLeaveCarryForwardPolicy> MstLeaveCarryForwardPolicies { get; set; }
        public DbSet<MstLeaveAdjustmentReason> MstLeaveAdjustmentReasons { get; set; }
        public DbSet<MstOvertimePolicy> MstOvertimePolicies { get; set; }
        public DbSet<MstOvertimeRate> MstOvertimeRates { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - LEAVE AND OVERTIME

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - TRAVEL AND EXPENSE
        public DbSet<MstTravelType> MstTravelTypes { get; set; }
        public DbSet<MstTravelPolicy> MstTravelPolicies { get; set; }
        public DbSet<MstTravelClass> MstTravelClasses { get; set; }
        public DbSet<MstTravelExpenseCategory> MstTravelExpenseCategories { get; set; }
        public DbSet<MstTravelAllowanceRate> MstTravelAllowanceRates { get; set; }
        public DbSet<MstTravelDestinationZone> MstTravelDestinationZones { get; set; }
        public DbSet<MstExpenseCategory> MstExpenseCategories { get; set; }
        public DbSet<MstReimbursementPolicy> MstReimbursementPolicies { get; set; }
        public DbSet<MstPaymentSettlementMethod> MstPaymentSettlementMethods { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - TRAVEL AND EXPENSE

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - PAYROLL AND BENEFIT
        public DbSet<MstPayrollPeriod> MstPayrollPeriods { get; set; }
        public DbSet<MstPayrollComponent> MstPayrollComponents { get; set; }
        public DbSet<MstPayrollComponentCategory> MstPayrollComponentCategories { get; set; }
        public DbSet<MstSalaryStructure> MstSalaryStructures { get; set; }
        public DbSet<MstSalaryStructureAllowance> MstSalaryStructureAllowances { get; set; }
        public DbSet<MstSalaryGrade> MstSalaryGrades { get; set; }
        public DbSet<MstAllowanceType> MstAllowanceTypes { get; set; }
        public DbSet<MstDeductionType> MstDeductionTypes { get; set; }
        public DbSet<MstShiftAllowancePolicy> MstShiftAllowancePolicies { get; set; }
        public DbSet<MstOnCallAllowancePolicy> MstOnCallAllowancePolicies { get; set; }
        public DbSet<MstHazardAllowancePolicy> MstHazardAllowancePolicies { get; set; }
        public DbSet<MstBenefitPlan> MstBenefitPlans { get; set; }
        public DbSet<MstBenefitType> MstBenefitTypes { get; set; }
        public DbSet<MstBenefitEligibilityRule> MstBenefitEligibilityRules { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - PAYROLL AND BENEFIT

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - COMPETENCY AND CREDENTIAL
        public DbSet<MstCompetency> MstCompetencies { get; set; }
        public DbSet<MstPositionCompetencyRequirement> MstPositionCompetencyRequirements { get; set; }
        public DbSet<MstTrainingCatalog> MstTrainingCatalogs { get; set; }
        public DbSet<MstTrainingCategory> MstTrainingCategories { get; set; }
        public DbSet<MstCertificationType> MstCertificationTypes { get; set; }
        public DbSet<MstLicenseType> MstLicenseTypes { get; set; }
        public DbSet<MstProfession> MstProfessions { get; set; }
        public DbSet<MstSpecialization> MstSpecializations { get; set; }
        public DbSet<MstCredentialingRequirement> MstCredentialingRequirements { get; set; }
        public DbSet<MstClinicalPrivilegeCatalog> MstClinicalPrivilegeCatalogs { get; set; }
        public DbSet<MstMandatoryTrainingRule> MstMandatoryTrainingRules { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - COMPETENCY AND CREDENTIAL

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - PERFORMANCE
        public DbSet<MstPerformanceCycle> MstPerformanceCycles { get; set; }
        public DbSet<MstPerformanceRatingScale> MstPerformanceRatingScales { get; set; }
        public DbSet<MstPerformanceTemplate> MstPerformanceTemplates { get; set; }
        public DbSet<MstPerformanceTemplateDetail> MstPerformanceTemplateDetails { get; set; }
        public DbSet<MstKpiCatalog> MstKpiCatalogs { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - PERFORMANCE

        #region CORPORATE - HUMAN RESOURCE - MASTER DATA - WORKFLOW
        public DbSet<MstApprovalDelegationPolicy> MstApprovalDelegationPolicies { get; set; }
        public DbSet<MstRequestReason> MstRequestReasons { get; set; }
        public DbSet<MstRejectionReason> MstRejectionReasons { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - MASTER DATA - WORKFLOW

        #region CORPORATE - HUMAN RESOURCE - WORKFORCE CORE
        public DbSet<WfpOrganizationAssignment> WfpOrganizationAssignments { get; set; }
        public DbSet<HrdPersonnelActionOrder> HrdPersonnelActionOrders { get; set; }
        public DbSet<HrdPersonnelActionOrderAttachment> HrdPersonnelActionOrderAttachments { get; set; }
        public DbSet<HrdInitialPlacementBatch> HrdInitialPlacementBatches { get; set; }
        public DbSet<HrdInitialPlacementBatchRow> HrdInitialPlacementBatchRows { get; set; }
        public DbSet<WfpBankAccount> WfpBankAccounts { get; set; }
        public DbSet<WfpDocument> WfpDocuments { get; set; }
        public DbSet<WfpEducation> WfpEducations { get; set; }
        public DbSet<WfpEmploymentHistory> WfpEmploymentHistories { get; set; }
        public DbSet<WfpContractHistory> WfpContractHistories { get; set; }
        public DbSet<WfpEmergencyContact> WfpEmergencyContacts { get; set; }
        public DbSet<WfpFamilyMember> WfpFamilyMembers { get; set; }
        public DbSet<WfpDependent> WfpDependents { get; set; }
        public DbSet<WfpAddress> WfpAddresses { get; set; }
        public DbSet<WfpPositionAssignment> WfpPositionAssignments { get; set; }
        public DbSet<WfpManagerAssignment> WfpManagerAssignments { get; set; }
        public DbSet<WfpSalaryAssignment> WfpSalaryAssignments { get; set; }
        public DbSet<TrxEmployeeProfileChangeRequest> TrxEmployeeProfileChangeRequests { get; set; }
        public DbSet<TrxEmployeeProfileChangeDetail> TrxEmployeeProfileChangeDetails { get; set; }
        public DbSet<TrxEmployeeProfileChangeVerification> TrxEmployeeProfileChangeVerifications { get; set; }
        public DbSet<TrxEmployeeTransfer> TrxEmployeeTransfers { get; set; }
        public DbSet<TrxEmployeePromotion> TrxEmployeePromotions { get; set; }
        public DbSet<TrxEmployeeDemotion> TrxEmployeeDemotions { get; set; }
        public DbSet<TrxEmployeeRotation> TrxEmployeeRotations { get; set; }
        public DbSet<TrxTemporaryAssignment> TrxTemporaryAssignments { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - WORKFORCE CORE

        #region CORPORATE - HUMAN RESOURCE - WORKFORCE PLANNING
        public DbSet<MstWorkforceRequirement> MstWorkforceRequirements { get; set; }
        public DbSet<MstStaffingStandard> MstStaffingStandards { get; set; }
        public DbSet<MstStaffingRatio> MstStaffingRatios { get; set; }
        public DbSet<MstShiftSkillRequirement> MstShiftSkillRequirements { get; set; }
        public DbSet<MstPositionHeadcountPlan> MstPositionHeadcountPlans { get; set; }
        public DbSet<TrxAnnualManpowerPlan> TrxAnnualManpowerPlans { get; set; }
        public DbSet<TrxManpowerPlanDetail> TrxManpowerPlanDetails { get; set; }
        public DbSet<TrxHeadcountRequest> TrxHeadcountRequests { get; set; }
        public DbSet<TrxStaffingGapAnalysis> TrxStaffingGapAnalyses { get; set; }
        public DbSet<TrxDailyStaffingRequirement> TrxDailyStaffingRequirements { get; set; }
        public DbSet<TrxWorkforceAllocation> TrxWorkforceAllocations { get; set; }

        // S-D1 Workforce Planning Core (BE-HRD-017)
        public DbSet<HrdStaffingStandard> HrdStaffingStandards { get; set; }
        public DbSet<HrdStaffingStandardLine> HrdStaffingStandardLines { get; set; }
        public DbSet<HrdStaffingSkillMixRule> HrdStaffingSkillMixRules { get; set; }
        public DbSet<HrdStaffingWorkloadInput> HrdStaffingWorkloadInputs { get; set; }
        public DbSet<HrdWorkforcePlanningSetting> HrdWorkforcePlanningSettings { get; set; }
        public DbSet<HrdPositionFormation> HrdPositionFormations { get; set; }
        public DbSet<HrdInitialFormationBatch> HrdInitialFormationBatches { get; set; }
        public DbSet<HrdInitialFormationBatchRow> HrdInitialFormationBatchRows { get; set; }
        public DbSet<HrdManpowerPlan> HrdManpowerPlans { get; set; }
        public DbSet<HrdManpowerPlanLine> HrdManpowerPlanLines { get; set; }
        public DbSet<HrdHeadcountRequest> HrdHeadcountRequests { get; set; }
        public DbSet<HrdHeadcountRequestSeat> HrdHeadcountRequestSeats { get; set; }
        public DbSet<HrdHeadcountRequestCancellation> HrdHeadcountRequestCancellations { get; set; }
        public DbSet<HrdFulfilmentPlanChange> HrdFulfilmentPlanChanges { get; set; }
        public DbSet<HrdStaffingGapSnapshot> HrdStaffingGapSnapshots { get; set; }
        public DbSet<HrdStaffingGapSnapshotLine> HrdStaffingGapSnapshotLines { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - WORKFORCE PLANNING

        #region CORPORATE - HUMAN RESOURCE - RECRUITMENT MANAGEMENT
        public DbSet<HrdJobRequisition> HrdJobRequisitions { get; set; }
        public DbSet<HrdJobVacancy> HrdJobVacancies { get; set; }
        public DbSet<HrdCandidate> HrdCandidates { get; set; }
        public DbSet<HrdCandidateApplication> HrdCandidateApplications { get; set; }
        public DbSet<HrdCandidateDocument> HrdCandidateDocuments { get; set; }
        public DbSet<HrdCandidateScreening> HrdCandidateScreenings { get; set; }
        public DbSet<HrdCandidateEvaluation> HrdCandidateEvaluations { get; set; }
        public DbSet<HrdJobOffer> HrdJobOffers { get; set; }
        public DbSet<HrdJobOfferApproval> HrdJobOfferApprovals { get; set; }
        public DbSet<HrdPreEmploymentMedicalCheck> HrdPreEmploymentMedicalChecks { get; set; }
        public DbSet<HrdTalentPool> HrdTalentPools { get; set; }
        public DbSet<HrdCandidateHiringHandoff> HrdCandidateHiringHandoffs { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - RECRUITMENT MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - LIFECYCLE MANAGEMENT
        public DbSet<WfpOffboardingChecklist> WfpOffboardingChecklists { get; set; }
        public DbSet<WfpOffboardingTask> WfpOffboardingTasks { get; set; }
        public DbSet<MstOnboardingTemplate> MstOnboardingTemplates { get; set; }
        public DbSet<MstOnboardingTemplateTask> MstOnboardingTemplateTasks { get; set; }
        public DbSet<MstOffboardingTemplate> MstOffboardingTemplates { get; set; }
        public DbSet<MstOffboardingTemplateTask> MstOffboardingTemplateTasks { get; set; }
        public DbSet<HrdOnboardingCase> HrdOnboardingCases { get; set; }
        public DbSet<HrdOnboardingCaseItem> HrdOnboardingCaseItems { get; set; }
        public DbSet<HrdOnboardingAccessRequest> HrdOnboardingAccessRequests { get; set; }
        public DbSet<HrdContractDecision> HrdContractDecisions { get; set; }
        public DbSet<HrdContractCorrection> HrdContractCorrections { get; set; }
        public DbSet<HrdInitialContractBatch> HrdInitialContractBatches { get; set; }
        public DbSet<HrdInitialContractBatchRow> HrdInitialContractBatchRows { get; set; }
        public DbSet<HrdProbation> HrdProbations { get; set; }
        public DbSet<HrdProbationAssessment> HrdProbationAssessments { get; set; }
        public DbSet<HrdClinicalPreceptorship> HrdClinicalPreceptorships { get; set; }
        public DbSet<HrdClinicalPreceptorshipPreceptor> HrdClinicalPreceptorshipPreceptors { get; set; }
        public DbSet<HrdEmploymentLifecycleSetting> HrdEmploymentLifecycleSettings { get; set; }
        public DbSet<TrxEmployeeSeparation> TrxEmployeeSeparations { get; set; }
        public DbSet<TrxResignationRequest> TrxResignationRequests { get; set; }
        public DbSet<TrxRetirement> TrxRetirements { get; set; }
        public DbSet<TrxTermination> TrxTerminations { get; set; }
        public DbSet<TrxExitClearance> TrxExitClearances { get; set; }
        public DbSet<TrxAssetReturn> TrxAssetReturns { get; set; }
        public DbSet<TrxAccessRevocation> TrxAccessRevocations { get; set; }
        public DbSet<TrxExitInterview> TrxExitInterviews { get; set; }
        public DbSet<TrxEmploymentCertificateRequest> TrxEmploymentCertificateRequests { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - LIFECYCLE MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - ATTENDANCE MANAGEMENT
        public DbSet<HrdAttendance> HrdAttendances { get; set; }
        public DbSet<HrdAttendanceRawLog> HrdAttendanceRawLogs { get; set; }
        public DbSet<HrdAttendanceProcessingRun> HrdAttendanceProcessingRuns { get; set; }
        public DbSet<HrdAttendancePeriod> HrdAttendancePeriods { get; set; }
        public DbSet<HrdAttendanceSchedulerJob> HrdAttendanceSchedulerJobs { get; set; }
        public DbSet<HrdAttendanceDaily> HrdAttendanceDailies { get; set; }
        public DbSet<HrdAttendanceDailySegment> HrdAttendanceDailySegments { get; set; }
        public DbSet<HrdAttendanceException> HrdAttendanceExceptions { get; set; }
        public DbSet<HrdAttendanceCorrectionRequest> HrdAttendanceCorrectionRequests { get; set; }
        public DbSet<HrdAttendanceCorrectionDetail> HrdAttendanceCorrectionDetails { get; set; }
        public DbSet<HrdAttendanceCorrectionApproval> HrdAttendanceCorrectionApprovals { get; set; }
        public DbSet<HrdMissingAttendance> HrdMissingAttendances { get; set; }
        public DbSet<HrdBusinessTripAttendance> HrdBusinessTripAttendances { get; set; }
        public DbSet<HrdRemoteAttendance> HrdRemoteAttendances { get; set; }
        public DbSet<HrdAttendanceSetting> HrdAttendanceSettings { get; set; }
        public DbSet<HrdEarlyLeavePermission> HrdEarlyLeavePermissions { get; set; }
        public DbSet<HrdOfficialDutyRequest> HrdOfficialDutyRequests { get; set; }
        public DbSet<HrdAttendancePeriodReopenLog> HrdAttendancePeriodReopenLogs { get; set; }
        public DbSet<HrdAttendanceDispensation> HrdAttendanceDispensations { get; set; }
        public DbSet<HrdStudyAssignment> HrdStudyAssignments { get; set; }
        public DbSet<HrdAttendanceDeviceIncident> HrdAttendanceDeviceIncidents { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - ATTENDANCE MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - SCHEDULING MANAGEMENT
        public DbSet<HrdSchedulingSetting> HrdSchedulingSettings { get; set; }
        public DbSet<HrdShiftAssignmentRevision> HrdShiftAssignmentRevisions { get; set; }
        public DbSet<HrdOnCallBackup> HrdOnCallBackups { get; set; }
        public DbSet<HrdOnCallCall> HrdOnCallCalls { get; set; }
        public DbSet<WfpWorkScheduleAssignment> WfpWorkScheduleAssignments { get; set; }
        public DbSet<WfpScheduleChangeRequest> WfpScheduleChangeRequests { get; set; }
        public DbSet<WfpShiftSwapRequest> WfpShiftSwapRequests { get; set; }
        public DbSet<TrxRosterPeriod> TrxRosterPeriods { get; set; }
        public DbSet<TrxRosterAssignment> TrxRosterAssignments { get; set; }
        public DbSet<TrxRosterApproval> TrxRosterApprovals { get; set; }
        public DbSet<TrxRosterPublication> TrxRosterPublications { get; set; }
        public DbSet<TrxShiftAssignment> TrxShiftAssignments { get; set; }
        public DbSet<TrxOnCallAssignment> TrxOnCallAssignments { get; set; }
        public DbSet<TrxShiftReplacement> TrxShiftReplacements { get; set; }
        public DbSet<TrxEmergencyStaffingRequest> TrxEmergencyStaffingRequests { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - SCHEDULING MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - LEAVE MANAGEMENT
        public DbSet<WfpLeaveBalance> WfpLeaveBalances { get; set; }
        public DbSet<TrxLeaveEntitlementPeriod> TrxLeaveEntitlementPeriods { get; set; }
        public DbSet<WfpLeaveRequest> WfpLeaveRequests { get; set; }
        public DbSet<TrxLeaveEntitlement> TrxLeaveEntitlements { get; set; }
        public DbSet<TrxLeaveAccrualRun> TrxLeaveAccrualRuns { get; set; }
        public DbSet<TrxLeaveAccrual> TrxLeaveAccruals { get; set; }
        public DbSet<TrxLeaveCarryForwardRun> TrxLeaveCarryForwardRuns { get; set; }
        public DbSet<TrxLeaveCarryForward> TrxLeaveCarryForwards { get; set; }
        public DbSet<TrxLeaveAdjustment> TrxLeaveAdjustments { get; set; }
        public DbSet<TrxLeaveBalanceTransaction> TrxLeaveBalanceTransactions { get; set; }
        public DbSet<TrxLeaveRequestApproval> TrxLeaveRequestApprovals { get; set; }
        public DbSet<TrxLeaveRequestAttachment> TrxLeaveRequestAttachments { get; set; }
        public DbSet<TrxLeaveCancellationRequest> TrxLeaveCancellationRequests { get; set; }
        public DbSet<TrxLeaveRecall> TrxLeaveRecalls { get; set; }
        public DbSet<TrxCompensatoryLeave> TrxCompensatoryLeaves { get; set; }
        public DbSet<TrxLeaveExecution> TrxLeaveExecutions { get; set; }
        public DbSet<TrxLeaveAttendanceIntegration> TrxLeaveAttendanceIntegrations { get; set; }
        public DbSet<TrxLeaveBalanceLedger> TrxLeaveBalanceLedgers { get; set; }
        public DbSet<TrxLeaveRecallRequest> TrxLeaveRecallRequests { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - LEAVE MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - OVERTIME MANAGEMENT
        public DbSet<TrxOvertimePlan> TrxOvertimePlans { get; set; }
        public DbSet<TrxOvertimePlanDetail> TrxOvertimePlanDetails { get; set; }
        public DbSet<WfpOvertimeRequest> WfpOvertimeRequests { get; set; }
        public DbSet<TrxOvertimeRequestDetail> TrxOvertimeRequestDetails { get; set; }
        public DbSet<TrxOvertimeRequestApproval> TrxOvertimeRequestApprovals { get; set; }
        public DbSet<TrxOvertimeRealization> TrxOvertimeRealizations { get; set; }
        public DbSet<TrxOvertimeRealizationDetail> TrxOvertimeRealizationDetails { get; set; }
        public DbSet<TrxOvertimeVerification> TrxOvertimeVerifications { get; set; }
        public DbSet<TrxCompensatoryTimeOff> TrxCompensatoryTimeOffs { get; set; }
        public DbSet<TrxOvertimePeriod> TrxOvertimePeriods { get; set; }
        public DbSet<TrxOvertimeSchedulerJob> TrxOvertimeSchedulerJobs { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - OVERTIME MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - BUSINESS TRAVEL MANAGEMENT
        public DbSet<TrxBusinessTravelRequest> TrxBusinessTravelRequests { get; set; }
        public DbSet<TrxBusinessTravelParticipant> TrxBusinessTravelParticipants { get; set; }
        public DbSet<TrxBusinessTravelApproval> TrxBusinessTravelApprovals { get; set; }
        public DbSet<TrxTravelItinerary> TrxTravelItineraries { get; set; }
        public DbSet<TrxTravelTransportation> TrxTravelTransportations { get; set; }
        public DbSet<TrxTravelAccommodation> TrxTravelAccommodations { get; set; }
        public DbSet<TrxTravelAdvanceRequest> TrxTravelAdvanceRequests { get; set; }
        public DbSet<TrxTravelAdvancePayment> TrxTravelAdvancePayments { get; set; }
        public DbSet<TrxTravelExpenseClaim> TrxTravelExpenseClaims { get; set; }
        public DbSet<TrxTravelExpenseItem> TrxTravelExpenseItems { get; set; }
        public DbSet<TrxTravelSettlement> TrxTravelSettlements { get; set; }
        public DbSet<TrxTravelDocument> TrxTravelDocuments { get; set; }
        public DbSet<TrxTravelAttendanceLink> TrxTravelAttendanceLinks { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - BUSINESS TRAVEL MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - EXPENSE MANAGEMENT
        public DbSet<TrxExpenseClaim> TrxExpenseClaims { get; set; }
        public DbSet<TrxExpenseClaimItem> TrxExpenseClaimItems { get; set; }
        public DbSet<TrxExpenseReceipt> TrxExpenseReceipts { get; set; }
        public DbSet<TrxExpenseApproval> TrxExpenseApprovals { get; set; }
        public DbSet<TrxExpenseVerification> TrxExpenseVerifications { get; set; }
        public DbSet<TrxExpensePayment> TrxExpensePayments { get; set; }
        public DbSet<TrxExpenseReversal> TrxExpenseReversals { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - EXPENSE MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - PAYROLL MANAGEMENT
        public DbSet<PrlPayroll> PrlPayrolls { get; set; }
        public DbSet<PrlTax> PrlTaxes { get; set; }
        public DbSet<PrlInsurance> PrlInsurances { get; set; }
        public DbSet<PrlTransportAllowancePolicy> PrlTransportAllowancePolicies { get; set; }
        public DbSet<PrlTransportAllowance> PrlTransportAllowances { get; set; }
        public DbSet<PrlTransportAllowanceTransaction> PrlTransportAllowanceTransactions { get; set; }
        public DbSet<PrlWorkforceAllowance> PrlWorkforceAllowances { get; set; }
        public DbSet<PrlAllowancePolicy> PrlAllowancePolicies { get; set; }
        public DbSet<PrlAllowancePolicyGradeRate> PrlAllowancePolicyGradeRates { get; set; }
        public DbSet<PrlAllowanceTargetRate> PrlAllowanceTargetRates { get; set; }
        public DbSet<PrlFundingSource> PrlFundingSources { get; set; }
        public DbSet<PrlComponentFundingSource> PrlComponentFundingSources { get; set; }
        public DbSet<PrlTaxPolicy> PrlTaxPolicies { get; set; }
        // PAY-BE-FIX-043: tabel disiapkan pemilik lewat migration; mesin hitung hanya membacanya bila iuran BPJS sudah diaktifkan.
        public DbSet<PrlBpjsProgramRate> PrlBpjsProgramRates { get; set; }
        // PAY-BE-FIX-044: kepesertaan BPJS per orang dan program (tabel disiapkan pemilik).
        public DbSet<PrlBpjsMembership> PrlBpjsMemberships { get; set; }
        // PAY-BE-FIX-016: tabel dibuat lewat DDL pemilik (PAY-BE-FIX-015 bagian 9.1). Hanya dibaca setelah keberadaannya diperiksa (PayrollOpeningTaxBalanceStoreSource).
        public DbSet<PrlOpeningTaxBalance> PrlOpeningTaxBalances { get; set; }
        public DbSet<PrlPayrollRun> PrlPayrollRuns { get; set; }
        public DbSet<PrlPayrollRunEmployee> PrlPayrollRunEmployees { get; set; }
        public DbSet<HrdPayrollSetting> HrdPayrollSettings { get; set; }
        public DbSet<TrxPayrollVarianceAlert> TrxPayrollVarianceAlerts { get; set; }
        public DbSet<TrxPayrollHandoffBatch> TrxPayrollHandoffBatches { get; set; }
        public DbSet<PrlPayrollEmployeeComponent> PrlPayrollEmployeeComponents { get; set; }
        public DbSet<PrlPayrollAttendanceInput> PrlPayrollAttendanceInputs { get; set; }
        public DbSet<PrlPayrollOvertimeInput> PrlPayrollOvertimeInputs { get; set; }
        public DbSet<PrlPayrollVariableInput> PrlPayrollVariableInputs { get; set; }
        public DbSet<PrlPayrollAdjustment> PrlPayrollAdjustments { get; set; }
        public DbSet<PrlPayrollApproval> PrlPayrollApprovals { get; set; }
        public DbSet<PrlPayrollPayment> PrlPayrollPayments { get; set; }
        public DbSet<PrlPayrollPayslip> PrlPayrollPayslips { get; set; }
        public DbSet<PrlPayrollReversal> PrlPayrollReversals { get; set; }
        public DbSet<PrlMedicalServiceFeeCalculation> PrlMedicalServiceFeeCalculations { get; set; }
        public DbSet<PrlMedicalServiceFeePayment> PrlMedicalServiceFeePayments { get; set; }
        public DbSet<HrdRestitutionSetting> HrdRestitutionSettings { get; set; }
        public DbSet<HrdPayslipPinLockout> HrdPayslipPinLockouts { get; set; }
        public DbSet<HrdPayslipPinSession> HrdPayslipPinSessions { get; set; }
        public DbSet<TrxEmployeeRestitutionClaim> TrxEmployeeRestitutionClaims { get; set; }
        public DbSet<TrxPayrollRestitution> TrxPayrollRestitutions { get; set; }
        public DbSet<TrxPayrollDeductionSchedule> TrxPayrollDeductionSchedules { get; set; }
        public DbSet<TrxPayrollDeductionItem> TrxPayrollDeductionItems { get; set; }
        public DbSet<TrxCashierDisbursementVoucher> TrxCashierDisbursementVouchers { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - PAYROLL MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - BENEFIT MANAGEMENT
        public DbSet<HrdBenefitGradeEligibility> HrdBenefitGradeEligibilities { get; set; }
        public DbSet<TrxEmployeeBenefitEnrollment> TrxEmployeeBenefitEnrollments { get; set; }
        public DbSet<TrxEmployeeBenefitDependent> TrxEmployeeBenefitDependents { get; set; }
        public DbSet<HrdBenefitBalanceMovement> HrdBenefitBalanceMovements { get; set; }
        public DbSet<TrxEmployeeInsuranceEnrollment> TrxEmployeeInsuranceEnrollments { get; set; }
        public DbSet<TrxBenefitClaim> TrxBenefitClaims { get; set; }
        public DbSet<TrxBenefitClaimItem> TrxBenefitClaimItems { get; set; }
        public DbSet<TrxBenefitClaimDocument> TrxBenefitClaimDocuments { get; set; }
        public DbSet<TrxBenefitClaimApproval> TrxBenefitClaimApprovals { get; set; }
        public DbSet<TrxEmployeeLoan> TrxEmployeeLoans { get; set; }
        public DbSet<TrxEmployeeLoanInstallment> TrxEmployeeLoanInstallments { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - BENEFIT MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - CREDENTIALING MANAGEMENT
        public DbSet<MstCredentialingCommittee> MstCredentialingCommittees { get; set; }
        public DbSet<TrxSpkRkkIssuance> TrxSpkRkkIssuances { get; set; }
        public DbSet<TrxClinicalPrivilegeEmergencyOverrideLog> TrxClinicalPrivilegeEmergencyOverrideLogs { get; set; }
        public DbSet<WfpCertification> WfpCertifications { get; set; }
        public DbSet<WfpCredentialLicense> WfpCredentialLicenses { get; set; }
        public DbSet<WfpClinicalPrivilege> WfpClinicalPrivileges { get; set; }
        public DbSet<WfpComplianceAlert> WfpComplianceAlerts { get; set; }
        public DbSet<WfpComplianceAlertLog> WfpComplianceAlertLogs { get; set; }
        public DbSet<TrxCredentialingApplication> TrxCredentialingApplications { get; set; }
        public DbSet<TrxCredentialingDocument> TrxCredentialingDocuments { get; set; }
        public DbSet<TrxCredentialingVerification> TrxCredentialingVerifications { get; set; }
        public DbSet<TrxCredentialingCommitteeReview> TrxCredentialingCommitteeReviews { get; set; }
        public DbSet<TrxCredentialingDecision> TrxCredentialingDecisions { get; set; }
        public DbSet<TrxRecredentialingApplication> TrxRecredentialingApplications { get; set; }
        public DbSet<TrxLicenseRenewalRequest> TrxLicenseRenewalRequests { get; set; }
        public DbSet<TrxCertificationRenewalRequest> TrxCertificationRenewalRequests { get; set; }
        public DbSet<TrxClinicalPrivilegeRequest> TrxClinicalPrivilegeRequests { get; set; }
        public DbSet<TrxClinicalPrivilegeAssessment> TrxClinicalPrivilegeAssessments { get; set; }
        public DbSet<TrxClinicalPrivilegeApproval> TrxClinicalPrivilegeApprovals { get; set; }
        public DbSet<TrxClinicalPrivilegeSuspension> TrxClinicalPrivilegeSuspensions { get; set; }
        public DbSet<TrxClinicalPrivilegeRevocation> TrxClinicalPrivilegeRevocations { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - CREDENTIALING MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - LEARNING AND DEVELOPMENT
        public DbSet<WfpTrainingRecord> WfpTrainingRecords { get; set; }
        public DbSet<WfpCompetencyAssessment> WfpCompetencyAssessments { get; set; }
        public DbSet<TrxTrainingPlan> TrxTrainingPlans { get; set; }
        public DbSet<TrxTrainingSession> TrxTrainingSessions { get; set; }
        public DbSet<TrxTrainingParticipant> TrxTrainingParticipants { get; set; }
        public DbSet<TrxTrainingEnrollmentRequest> TrxTrainingEnrollmentRequests { get; set; }
        public DbSet<TrxTrainingAttendance> TrxTrainingAttendances { get; set; }
        public DbSet<TrxTrainingAssessment> TrxTrainingAssessments { get; set; }
        public DbSet<TrxTrainingResult> TrxTrainingResults { get; set; }
        public DbSet<TrxTrainingEvaluation> TrxTrainingEvaluations { get; set; }
        public DbSet<TrxTrainingCertificate> TrxTrainingCertificates { get; set; }
        public DbSet<TrxIndividualDevelopmentPlan> TrxIndividualDevelopmentPlans { get; set; }
        public DbSet<TrxTrainingBudget> TrxTrainingBudgets { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models.HrdTrainingBondContract> HrdTrainingBondContracts { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models.HrdShiftBuddySafeguard> HrdShiftBuddySafeguards { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models.HrdPlataranSehatSkpRecord> HrdPlataranSehatSkpRecords { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - LEARNING AND DEVELOPMENT

        #region CORPORATE - HUMAN RESOURCE - PERFORMANCE MANAGEMENT
        public DbSet<WfpPerformanceReview> WfpPerformanceReviews { get; set; }
        public DbSet<WfpPerformanceReviewDetail> WfpPerformanceReviewDetails { get; set; }
        public DbSet<HrdPerformanceCycle> HrdPerformanceCycles { get; set; }
        public DbSet<TrxEmployeeGoal> TrxEmployeeGoals { get; set; }
        public DbSet<TrxEmployeeKpiTarget> TrxEmployeeKpiTargets { get; set; }
        public DbSet<TrxSelfAssessment> TrxSelfAssessments { get; set; }
        public DbSet<TrxManagerAssessment> TrxManagerAssessments { get; set; }
        public DbSet<TrxPeerFeedback> TrxPeerFeedbacks { get; set; }
        public DbSet<TrxPerformanceCheckIn> TrxPerformanceCheckIns { get; set; }
        public DbSet<TrxCalibrationSession> TrxCalibrationSessions { get; set; }
        public DbSet<HrdPerformanceImprovementPlan> HrdPerformanceImprovementPlans { get; set; }

        // Sub-Modul 15: OPPE & FPPE (Clinical Performance Evaluation)
        public DbSet<MstOppeMetricCatalog> MstOppeMetricCatalogs { get; set; }
        public DbSet<HrdOppeEvaluationPeriod> HrdOppeEvaluationPeriods { get; set; }
        public DbSet<HrdOppeStaffEvaluation> HrdOppeStaffEvaluations { get; set; }
        public DbSet<HrdOppeStaffEvaluationDetail> HrdOppeStaffEvaluationDetails { get; set; }
        public DbSet<HrdFppeEngagement> HrdFppeEngagements { get; set; }
        public DbSet<HrdFppeCaseLog> HrdFppeCaseLogs { get; set; }
        public DbSet<HrdFppeEvaluationConclusion> HrdFppeEvaluationConclusions { get; set; }
        public DbSet<HrdClinicalPeerReviewAuditLog> HrdClinicalPeerReviewAuditLogs { get; set; }
        public DbSet<HrdFppeTriggerEvent> HrdFppeTriggerEvents { get; set; }
        public DbSet<HrdRecredentialingTierOverride> HrdRecredentialingTierOverrides { get; set; }
        public DbSet<HrdRecredentialingVerdict> HrdRecredentialingVerdicts { get; set; }
        public DbSet<HrdSimrsPrivilegeSyncLog> HrdSimrsPrivilegeSyncLogs { get; set; }

        // Sub-Modul 17: Performance Management & Clinical Career (Slice S-C3, Kontrak v21)
        public DbSet<MstKpiMetricCatalog> MstKpiMetricCatalogs { get; set; }
        public DbSet<HrdPerformanceGoal> HrdPerformanceGoals { get; set; }
        public DbSet<HrdPerformanceAppraisal> HrdPerformanceAppraisals { get; set; }
        public DbSet<HrdPerformanceAppraisalDetail> HrdPerformanceAppraisalDetails { get; set; }
        public DbSet<HrdPerformanceCalibrationSession> HrdPerformanceCalibrationSessions { get; set; }
        public DbSet<HrdPerformancePipActionLog> HrdPerformancePipActionLogs { get; set; }
        public DbSet<HrdClinicalCareerLadderReview> HrdClinicalCareerLadderReviews { get; set; }
        public DbSet<HrdPerformanceAppraisalDispute> HrdPerformanceAppraisalDisputes { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - PERFORMANCE MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - OCCUPATIONAL HEALTH MANAGEMENT
        public DbSet<WfpHealthRecord> WfpHealthRecords { get; set; }
        public DbSet<TrxEmployeeMedicalExamination> TrxEmployeeMedicalExaminations { get; set; }
        public DbSet<TrxEmployeeVaccination> TrxEmployeeVaccinations { get; set; }
        public DbSet<TrxEmployeeFitnessToWork> TrxEmployeeFitnessToWorks { get; set; }
        public DbSet<TrxWorkRestriction> TrxWorkRestrictions { get; set; }
        public DbSet<TrxOccupationalExposure> TrxOccupationalExposures { get; set; }
        public DbSet<TrxNeedleStickIncident> TrxNeedleStickIncidents { get; set; }
        public DbSet<TrxEmployeeInjury> TrxEmployeeInjuries { get; set; }
        public DbSet<TrxReturnToWorkAssessment> TrxReturnToWorkAssessments { get; set; }
        public DbSet<TrxEmployeeHealthSurveillance> TrxEmployeeHealthSurveillances { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - OCCUPATIONAL HEALTH MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - EMPLOYEE RELATION MANAGEMENT
        public DbSet<MstDisciplinaryActionType> MstDisciplinaryActionTypes { get; set; }
        public DbSet<MstViolationType> MstViolationTypes { get; set; }
        public DbSet<MstSanctionType> MstSanctionTypes { get; set; }
        public DbSet<MstEmployeeRelationCaseType> MstEmployeeRelationCaseTypes { get; set; }
        public DbSet<WfpDisciplinaryAction> WfpDisciplinaryActions { get; set; }
        public DbSet<TrxEmployeeIncidentReport> TrxEmployeeIncidentReports { get; set; }
        public DbSet<TrxEmployeeGrievance> TrxEmployeeGrievances { get; set; }
        public DbSet<TrxWorkplaceInvestigation> TrxWorkplaceInvestigations { get; set; }
        public DbSet<TrxInvestigationEvidence> TrxInvestigationEvidences { get; set; }
        public DbSet<TrxDisciplinaryCase> TrxDisciplinaryCases { get; set; }
        public DbSet<TrxDisciplinaryDecision> TrxDisciplinaryDecisions { get; set; }
        public DbSet<HrdEmployeeRecognition> HrdEmployeeRecognitions { get; set; }
        public DbSet<HrdDisciplinaryIncidentReport> HrdDisciplinaryIncidentReports { get; set; }
        public DbSet<HrdDisciplinaryInvestigationRecord> HrdDisciplinaryInvestigationRecords { get; set; }
        public DbSet<HrdDisciplinarySanction> HrdDisciplinarySanctions { get; set; }
        public DbSet<HrdDisciplinarySuspension> HrdDisciplinarySuspensions { get; set; }
        public DbSet<HrdSuspensionAccessAction> HrdSuspensionAccessActions { get; set; }
        public DbSet<HrdBipartiteNegotiationForum> HrdBipartiteNegotiationForums { get; set; }
        public DbSet<HrdSeveranceCalculation> HrdSeveranceCalculations { get; set; }
        public DbSet<HrdExitClearanceProcess> HrdExitClearanceProcesses { get; set; }
        public DbSet<HrdExitClearanceChecklist> HrdExitClearanceChecklists { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - EMPLOYEE RELATION MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - HR SERVICE MANAGEMENT
        public DbSet<MstHrServiceCategory> MstHrServiceCategories { get; set; }
        public DbSet<MstHrServiceType> MstHrServiceTypes { get; set; }
        public DbSet<MstEmployeeDocumentType> MstEmployeeDocumentTypes { get; set; }
        public DbSet<TrxHrServiceRequest> TrxHrServiceRequests { get; set; }
        public DbSet<TrxHrServiceRequestComment> TrxHrServiceRequestComments { get; set; }
        public DbSet<TrxHrServiceRequestAttachment> TrxHrServiceRequestAttachments { get; set; }
        public DbSet<TrxEmployeeDocumentRequest> TrxEmployeeDocumentRequests { get; set; }
        public DbSet<TrxEmployeeDocumentIssuance> TrxEmployeeDocumentIssuances { get; set; }
        public DbSet<HrdProfileChangeHistory> HrdProfileChangeHistories { get; set; }
        public DbSet<HrdPinAttemptRecord> HrdPinAttemptRecords { get; set; }
        public DbSet<HrdNotification> HrdNotifications { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - HR SERVICE MANAGEMENT

        #region CORPORATE - HUMAN RESOURCE - WORKFLOW MANAGEMENT
        public DbSet<MstWorkflowCategory> MstWorkflowCategories { get; set; }
        public DbSet<MstWorkflowDefinition> MstWorkflowDefinitions { get; set; }
        public DbSet<MstWorkflowStep> MstWorkflowSteps { get; set; }
        public DbSet<MstApprovalMatrix> MstApprovalMatrices { get; set; }
        public DbSet<TrxWorkflowInstance> TrxWorkflowInstances { get; set; }
        public DbSet<TrxWorkflowStepInstance> TrxWorkflowStepInstances { get; set; }
        public DbSet<TrxApprovalAction> TrxApprovalActions { get; set; }
        public DbSet<TrxApprovalDelegation> TrxApprovalDelegations { get; set; }
        public DbSet<TrxWorkflowComment> TrxWorkflowComments { get; set; }
        public DbSet<TrxWorkflowAttachment> TrxWorkflowAttachments { get; set; }
        public DbSet<TrxWorkflowStatusHistory> TrxWorkflowStatusHistories { get; set; }
        public DbSet<TrxWorkflowApproverAssignment> TrxWorkflowApproverAssignments { get; set; }
        #endregion CORPORATE - HUMAN RESOURCE - WORKFLOW MANAGEMENT

        #region CORPORATE - ACCOUNTING MANAGEMENT - MASTER DATA
        public DbSet<AccChartOfAccount> AccChartOfAccounts { get; set; }
        public DbSet<AccJournalType> AccJournalTypes { get; set; }
        public DbSet<AccAccountingConfiguration> AccAccountingConfigurations { get; set; }
        public DbSet<AccEventType> AccEventTypes { get; set; }
        public DbSet<AccPostingRule> AccPostingRules { get; set; }
        public DbSet<AccPostingRuleLine> AccPostingRuleLines { get; set; }
        #endregion CORPORATE - ACCOUNTING MANAGEMENT - MASTER DATA

        #region CORPORATE - ACCOUNTING MANAGEMENT - ACCOUNTING EVENT
        public DbSet<AccAccountingEvent> AccAccountingEvents { get; set; }
        public DbSet<AccAccountingEventAttempt> AccAccountingEventAttempts { get; set; }
        public DbSet<AccAccountingEventComponent> AccAccountingEventComponents { get; set; }
        #endregion CORPORATE - ACCOUNTING MANAGEMENT - ACCOUNTING EVENT

        #region CORPORATE - ACCOUNTING MANAGEMENT - ACCOUNTING PERIOD
        public DbSet<AccAccountingPeriod> AccAccountingPeriods { get; set; }
        public DbSet<AccPeriodClosingApproval> AccPeriodClosingApprovals { get; set; }
        #endregion CORPORATE - ACCOUNTING MANAGEMENT - ACCOUNTING PERIOD

        #region CORPORATE - ACCOUNTING MANAGEMENT - JOURNAL MANAGEMENT
        public DbSet<AccJournal> AccJournals { get; set; }
        public DbSet<AccJournalLine> AccJournalLines { get; set; }
        public DbSet<AccJournalApproval> AccJournalApprovals { get; set; }
        public DbSet<AccNumberSeries> AccNumberSeries { get; set; }
        #endregion CORPORATE - ACCOUNTING MANAGEMENT - JOURNAL MANAGEMENT

        #region CORPORATE - ACCOUNTING MANAGEMENT - RECURRING JOURNAL
        public DbSet<AccRecurringJournalTemplate> AccRecurringJournalTemplates { get; set; }
        public DbSet<AccRecurringJournalTemplateLine> AccRecurringJournalTemplateLines { get; set; }
        public DbSet<AccRecurringJournalRun> AccRecurringJournalRuns { get; set; }
        #endregion CORPORATE - ACCOUNTING MANAGEMENT - RECURRING JOURNAL

        #region CORPORATE - ACCOUNTING MANAGEMENT - RECONCILIATION
        public DbSet<AccSubledgerBalance> AccSubledgerBalances { get; set; }
        #endregion CORPORATE - ACCOUNTING MANAGEMENT - RECONCILIATION

        #region CORPORATE - CUSTOMER RELATIONSHIP MANAGEMENT
        // crm-membership revisi 2, BE-CRM-101 (registry Crm / ACTIVE, BE-CRM-100). Tujuh belas tabel MVP-5 di
        // Areas/Corporate/CustomerRelationshipManagement: master (3), bersama (3), pengaduan (3), survei (5),
        // pengingat (1), profil kontak (2). Pasien, kunjungan, episode, departemen, dan unit layanan tetap
        // milik modulnya dan hanya dirujuk lewat FK.
        public DbSet<MstCrmComplaintCategory> MstCrmComplaintCategories { get; set; }
        public DbSet<MstCrmComplaintLevelTarget> MstCrmComplaintLevelTargets { get; set; }
        public DbSet<MstCrmSetting> MstCrmSettings { get; set; }
        public DbSet<CrmStatusHistory> CrmStatusHistories { get; set; }
        public DbSet<CrmEmailAttempt> CrmEmailAttempts { get; set; }
        public DbSet<CrmJobCheckpoint> CrmJobCheckpoints { get; set; }
        public DbSet<CrmServiceComplaint> CrmServiceComplaints { get; set; }
        public DbSet<CrmServiceComplaintEvent> CrmServiceComplaintEvents { get; set; }
        public DbSet<CrmServiceComplaintResponse> CrmServiceComplaintResponses { get; set; }
        public DbSet<CrmSurveyQuestionnaire> CrmSurveyQuestionnaires { get; set; }
        public DbSet<CrmSurveyQuestion> CrmSurveyQuestions { get; set; }
        public DbSet<CrmSurveyInvitation> CrmSurveyInvitations { get; set; }
        public DbSet<CrmSurveyResponse> CrmSurveyResponses { get; set; }
        public DbSet<CrmSurveyAnswer> CrmSurveyAnswers { get; set; }
        public DbSet<CrmFollowUpTask> CrmFollowUpTasks { get; set; }
        public DbSet<CrmContactProfile> CrmContactProfiles { get; set; }
        public DbSet<CrmContactProfileEvent> CrmContactProfileEvents { get; set; }
        #endregion CORPORATE - CUSTOMER RELATIONSHIP MANAGEMENT

        #region CORPORATE - ASSET MANAGEMENT - MASTER DATA
        // AST-BP-001 register, BE-AST-002. Delapan master modul Manajemen Aset & Inventaris di
        // AssetManagement/MasterData (baris registry Mst; transaksi modul memakai Ast). Unit organisasi,
        // ruangan klinis, badan hukum, dan site tetap milik HR/HealthServices dan hanya dirujuk lewat FK.
        public DbSet<MstAssetCategory> MstAssetCategories { get; set; }
        public DbSet<MstAssetClassification> MstAssetClassifications { get; set; }
        public DbSet<MstAssetGroup> MstAssetGroups { get; set; }
        public DbSet<MstAssetOwnershipType> MstAssetOwnershipTypes { get; set; }
        public DbSet<MstAssetDocumentType> MstAssetDocumentTypes { get; set; }
        public DbSet<MstAssetCategoryDocumentRequirement> MstAssetCategoryDocumentRequirements { get; set; }
        public DbSet<MstAssetLocation> MstAssetLocations { get; set; }
        public DbSet<MstAssetSetting> MstAssetSettings { get; set; }
        #endregion CORPORATE - ASSET MANAGEMENT - MASTER DATA

        #region CORPORATE - ASSET MANAGEMENT - REGISTER
        // AST-BP-001 register, BE-AST-003. Dua belas tabel transaksi register aset (registry Ast / ACTIVE):
        // aset, penempatan, penyerahan, laporan kondisi, linimasa, dokumen, lampiran, pemanfaatan, impor.
        // AstAssetHistory hanya ditulis AssetHistoryService dan tidak pernah diubah atau dihapus (AST-DES-004).
        public DbSet<AstAsset> AstAssets { get; set; }
        public DbSet<AstAssetPlacement> AstAssetPlacements { get; set; }
        public DbSet<AstAssetHandover> AstAssetHandovers { get; set; }
        public DbSet<AstAssetHandoverItem> AstAssetHandoverItems { get; set; }
        public DbSet<AstConditionReport> AstConditionReports { get; set; }
        public DbSet<AstAssetHistory> AstAssetHistories { get; set; }
        public DbSet<AstAssetDocument> AstAssetDocuments { get; set; }
        public DbSet<AstAttachment> AstAttachments { get; set; }
        public DbSet<AstUtilization> AstUtilizations { get; set; }
        public DbSet<AstUtilizationItem> AstUtilizationItems { get; set; }
        public DbSet<AstImportBatch> AstImportBatches { get; set; }
        public DbSet<AstImportBatchRow> AstImportBatchRows { get; set; }
        #endregion CORPORATE - ASSET MANAGEMENT - REGISTER

        #region CORPORATE - ASSET MANAGEMENT - VALUATION
        public DbSet<AstValuationParameter> AstValuationParameters { get; set; }
        public DbSet<AstDepreciationPolicy> AstDepreciationPolicies { get; set; }
        public DbSet<AstAssetBook> AstAssetBooks { get; set; }
        public DbSet<AstAssetValueEntry> AstAssetValueEntries { get; set; }
        public DbSet<AstAccountingOutbox> AstAccountingOutboxes { get; set; }
        public DbSet<AstDepreciationRun> AstDepreciationRuns { get; set; }
        public DbSet<AstDepreciationRunLine> AstDepreciationRunLines { get; set; }
        public DbSet<AstValueChangeRequest> AstValueChangeRequests { get; set; }
        public DbSet<AstSubledgerAccountSetup> AstSubledgerAccountSetups { get; set; }
        public DbSet<AstUnitCostCenter> AstUnitCostCenters { get; set; }
        #endregion CORPORATE - ASSET MANAGEMENT - VALUATION

        #region CORPORATE - ASSET MANAGEMENT - MOVEMENT
        public DbSet<AstTransfer> AstTransfers { get; set; }
        public DbSet<AstTransferItem> AstTransferItems { get; set; }
        public DbSet<AstLoan> AstLoans { get; set; }
        public DbSet<AstLoanItem> AstLoanItems { get; set; }
        public DbSet<AstLoanExtension> AstLoanExtensions { get; set; }
        #endregion CORPORATE - ASSET MANAGEMENT - MOVEMENT

        #region CORPORATE - ASSET MANAGEMENT - PHYSICAL INVENTORY
        public DbSet<AstStockTakeSession> AstStockTakeSessions { get; set; }
        public DbSet<AstStockTakeTeamMember> AstStockTakeTeamMembers { get; set; }
        public DbSet<AstStockTakeExpectedItem> AstStockTakeExpectedItems { get; set; }
        public DbSet<AstStockTakeScan> AstStockTakeScans { get; set; }
        public DbSet<AstStockTakeResult> AstStockTakeResults { get; set; }
        public DbSet<AstStockTakeFollowUp> AstStockTakeFollowUps { get; set; }
        #endregion CORPORATE - ASSET MANAGEMENT - PHYSICAL INVENTORY

        #endregion CORPORATE

        #region HEALTH SERVICE        
        public DbSet<MstAgeCategory> MstAgeCategories { get; set; }
        public DbSet<MstServiceUnit> MstServiceUnits { get; set; }
        public DbSet<MstClinic> MstClinics { get; set; }
        public DbSet<MstPatientClass> MstPatientClasses { get; set; }
        public DbSet<MstTariffCategory> MstTariffCategories { get; set; }
        public DbSet<MstTariff> MstTariffs { get; set; }

        /// <summary>Child Tarif UC: komponen Unit Cost beserta tarif dan statusnya.</summary>
        public DbSet<MstUnitCostComponent> MstUnitCostComponents { get; set; }
        public DbSet<MstRoom> MstRooms { get; set; }
        public DbSet<MstBed> MstBeds { get; set; }

        /// <summary>Catatan run impor susunan denah (<c>BE-RWI-237</c>, kamus data 22.2.3, migration <c>M-DNH-3</c>).</summary>
        public DbSet<MstFloorPlanImportRun> MstFloorPlanImportRuns { get; set; }
        public DbSet<MstMembershipTier> MstMembershipTiers { get; set; }
        public DbSet<MstPatient> MstPatients { get; set; }
        public DbSet<PatNewbornBirthSequence> PatNewbornBirthSequences { get; set; }
        public DbSet<MstPatientMembership> MstPatientMemberships { get; set; }
        public DbSet<PatMembershipStatusHistory> PatMembershipStatusHistories { get; set; }
        public DbSet<MstPatientIdentityDocument> MstPatientIdentityDocuments { get; set; }
        public DbSet<MstPatientRelationship> MstPatientRelationships { get; set; }
        public DbSet<MstPatientEmergencyContact> MstPatientEmergencyContacts { get; set; }
        public DbSet<MstInsuranceProvider> MstInsuranceProviders { get; set; }
        public DbSet<MstPatientInsurance> MstPatientInsurances { get; set; }
        public DbSet<MstCompanyGuarantor> MstCompanyGuarantors { get; set; }
        public DbSet<MstCompanyGuarantorReimbursementRoute> MstCompanyGuarantorReimbursementRoutes { get; set; }
        public DbSet<MstPatientCompanyGuarantor> MstPatientCompanyGuarantors { get; set; }
        public DbSet<PatEmployeeBenefitCardSync> PatEmployeeBenefitCardSyncs { get; set; }
        public DbSet<MstPaymentMethod> MstPaymentMethods { get; set; }
        public DbSet<MstPaymentMethodAccount> MstPaymentMethodAccounts { get; set; }
        public DbSet<MstAdministrationFeePolicy> MstAdministrationFeePolicies { get; set; }
        public DbSet<MstBillingSyncPolicy> MstBillingSyncPolicies { get; set; }
        public DbSet<MstDiscountPolicy> MstDiscountPolicies { get; set; }
        public DbSet<MstTaxRule> MstTaxRules { get; set; }
        public DbSet<MstRoomChargePolicy> MstRoomChargePolicies { get; set; }
        public DbSet<MstDepositPolicy> MstDepositPolicies { get; set; }
        public DbSet<MstRegister> MstRegisters { get; set; }
        public DbSet<BilInvoice> BilInvoices { get; set; }
        public DbSet<BilInvoiceItem> BilInvoiceItems { get; set; }
        public DbSet<BilInvoiceItemPayerAssignment> BilInvoiceItemPayerAssignments { get; set; }
        public DbSet<BilInvoiceItemBillingDisposition> BilInvoiceItemBillingDispositions { get; set; }
        public DbSet<BilInvoicePayerChangeCommand> BilInvoicePayerChangeCommands { get; set; }
        public DbSet<BilCalculationVersion> BilCalculationVersions { get; set; }
        public DbSet<BilDiscountApplication> BilDiscountApplications { get; set; }
        public DbSet<BilChargeReceipt> BilChargeReceipts { get; set; }
        public DbSet<BilAmbulanceTrip> BilAmbulanceTrips { get; set; }
        public DbSet<BilNumberSeries> BilNumberSeries { get; set; }
        public DbSet<BilDepositAccount> BilDepositAccounts { get; set; }
        public DbSet<BilDepositMovement> BilDepositMovements { get; set; }
        public DbSet<BilDepositPaymentOrder> BilDepositPaymentOrders { get; set; }
        public DbSet<BilDepositOrderPayment> BilDepositOrderPayments { get; set; }
        public DbSet<BilMembershipFeeCharge> BilMembershipFeeCharges { get; set; }
        public DbSet<BilMembershipFeeAllocation> BilMembershipFeeAllocations { get; set; }
        public DbSet<BilSettlement> BilSettlements { get; set; }
        public DbSet<BilTender> BilTenders { get; set; }
        public DbSet<BilPaymentAllocation> BilPaymentAllocations { get; set; }
        public DbSet<BilRefundableCredit> BilRefundableCredits { get; set; }
        public DbSet<BilRefundCase> BilRefundCases { get; set; }
        public DbSet<BilRefundLine> BilRefundLines { get; set; }
        public DbSet<BilRefundCaseItem> BilRefundCaseItems { get; set; }
        public DbSet<BilAdjustment> BilAdjustments { get; set; }
        public DbSet<BilWriteOffCase> BilWriteOffCases { get; set; }
        public DbSet<BilFinalizationRecord> BilFinalizationRecords { get; set; }
        public DbSet<BilArHandoff> BilArHandoffs { get; set; }
        public DbSet<BilPaymentReminder> BilPaymentReminders { get; set; }
        public DbSet<BilApHandoff> BilApHandoffs { get; set; }
        public DbSet<BilHandoffAdjustment> BilHandoffAdjustments { get; set; }
        public DbSet<BilCollectionHandoff> BilCollectionHandoffs { get; set; }
        public DbSet<BilPrescriptionClearanceHandoff> BilPrescriptionClearanceHandoffs { get; set; }
        public DbSet<BilInpatientClearanceHandoff> BilInpatientClearanceHandoffs { get; set; }

        /// <summary>
        /// Tanda terima ketukan pintu Rawat Inap — kontrak integrasi-billing 1.1.0 kamus data 6.7
        /// (<c>BE-RWI-149</c>, migration <c>I2</c>).
        /// </summary>
        public DbSet<BilInpatientEventReceipt> BilInpatientEventReceipts { get; set; }
        public DbSet<BilCashierShift> BilCashierShifts { get; set; }
        public DbSet<BilCashVarianceReview> BilCashVarianceReviews { get; set; }
        public DbSet<BilCashierShiftHandover> BilCashierShiftHandovers { get; set; }
        public DbSet<BilCashierShiftCommand> BilCashierShiftCommands { get; set; }
        // Petty Cash (Kas Kecil) — BE-BKC-033, PC-DES-001. Anggaran dan kategori dipindahkan
        // ke Corporate/FinanceManagement (Clean Architecture & DDD).
        public DbSet<MstPettyCashCategory> MstPettyCashCategories { get; set; }
        // Data induk Finance — BE-FIN-002, FIN-DES-003. MstBank Finance sengaja TIDAK dibuat:
        // "MstBank" sudah dipakai Areas/Administrator/MasterData (tabel dan controller aktif,
        // dipakai WfpBankAccount) — dipakai ulang apa adanya (keputusan pemilik repository,
        // 21 September 2026, preseden FIN-DEC-014/MstSupplier). MstBankAccount.BankId merujuk
        // MstBank milik Administrator, bukan master Bank baru. Lihat laporan task BE-FIN-002.
        public DbSet<MstBankAccount> MstBankAccounts { get; set; }
        public DbSet<MstCurrency> MstCurrencies { get; set; }
        public DbSet<MstExchangeRate> MstExchangeRates { get; set; }
        // BE-FIN-074, FIN-DES-086: ambang nilai pembayaran langsung, master berjejak satu baris aktif.
        public DbSet<MstDirectPaymentThreshold> MstDirectPaymentThresholds { get; set; }
        public DbSet<MstDirectPaymentThresholdProposal> MstDirectPaymentThresholdProposals { get; set; }
        public DbSet<MstDirectPaymentThresholdEvent> MstDirectPaymentThresholdEvents { get; set; }
        // BE-FIN-110, BE-FIN-115, FIN-DEC-222, FIN-DES-108: master peralihan periode pertama yang ditangani mesin payroll.
        public DbSet<MstPayrollDeductionCutover> MstPayrollDeductionCutovers { get; set; }
        // BE-FIN-005, FIN-DES-008: satu pintu masuk seluruh fakta dari Billing. Migration
        // AddFinanceBillingIntake (BE-FIN-007) dibuat tangan, belum dijalankan. Service konsumen
        // (FinanceBillingIntakeService) belum ada task pemilik eksplisit.
        public DbSet<FinBillingHandoffIntake> FinBillingHandoffIntakes { get; set; }
        // BE-FIN-006, FIN-DES-010..013: buku piutang. Migration AddFinanceReceivableAndCollection
        // (BE-FIN-007) dibuat tangan untuk 5 tabel ini saja.
        public DbSet<FinReceivable> FinReceivables { get; set; }
        public DbSet<FinReceivableItem> FinReceivableItems { get; set; }
        public DbSet<FinReceivableDocument> FinReceivableDocuments { get; set; }
        public DbSet<FinReceivableAdjustment> FinReceivableAdjustments { get; set; }
        public DbSet<FinReceivableWriteOff> FinReceivableWriteOffs { get; set; }
        public DbSet<FinReceivableWriteOffProposal> FinReceivableWriteOffProposals { get; set; }
        public DbSet<FinReceivableWriteOffProposalItem> FinReceivableWriteOffProposalItems { get; set; }
        // BE-FIN-058, FIN-DES-079: buku mutasi piutang.
        public DbSet<FinReceivableMovement> FinReceivableMovements { get; set; }
        // BE-FIN-092, FIN-DES-099: perjanjian angsuran piutang pegawai. Migration
        // AddFinanceReceivableInstallmentAndBenefitSettlement dibuat via CLI EF Core, belum diterapkan.
        public DbSet<FinReceivableInstallmentPlan> FinReceivableInstallmentPlans { get; set; }
        public DbSet<FinReceivableInstallment> FinReceivableInstallments { get; set; }
        // Penghubung bukti potong gaji ke baris angsuran (berkas tetap di FinTransactionProof). Migration AddInstallmentDeductionEvidence.
        public DbSet<FinReceivableInstallmentDeductionEvidence> FinReceivableInstallmentDeductionEvidences { get; set; }
        // BE-FIN-117, FIN-DES-106, FIN-DEC-220: batch hasil potongan gaji manual per periode.
        public DbSet<FinPayrollDeductionBatch> FinPayrollDeductionBatches { get; set; }
        public DbSet<FinPayrollDeductionBatchItem> FinPayrollDeductionBatchItems { get; set; }
        // LEGACY READ-ONLY (BE-FIN-092, FIN-DES-102): Penutupan Benefit dihapus; tabel dipertahankan sebagai riwayat/audit dan agar
        // snapshot migration konsisten. Tidak ada kode yang menulis ke dua DbSet ini.
        public DbSet<FinBenefitSettlement> FinBenefitSettlements { get; set; }
        public DbSet<FinBenefitSettlementItem> FinBenefitSettlementItems { get; set; }
        // BE-FIN-038, FIN-DES-041: Batch Tagihan AR ke penjamin. Migration
        // AddArInvoiceBatchAndReceiptDeduction — berkas migration MENUNGGU otorisasi terpisah
        // (prasyarat #10 01-backend-roadmap.md), belum dibuat pada task ini.
        public DbSet<FinReceivableInvoiceBatch> FinReceivableInvoiceBatches { get; set; }
        public DbSet<FinReceivableInvoiceBatchItem> FinReceivableInvoiceBatchItems { get; set; }
        public DbSet<FinNonPatientReceivable> FinNonPatientReceivables { get; set; }
        public DbSet<FinNonPatientReceivableSettlement> FinNonPatientReceivableSettlements { get; set; }
        // BE-FIN-016, FIN-DES-010..012: buku penerimaan. Migration AddFinanceCollection dibuat
        // tangan, belum dijalankan. FinReceiptAllocation belum punya penulis — pembagian
        // bayar-vs-piutang adalah tanggung jawab FinanceReceiptService (BE-FIN-017, BLOCKED).
        public DbSet<FinReceipt> FinReceipts { get; set; }
        public DbSet<FinReceiptAllocation> FinReceiptAllocations { get; set; }
        // BE-FIN-038, FIN-DES-048/049: potongan penerimaan piutang, bentuk revisi 5 (D.3/D.4(c)) —
        // MENGGANTIKAN §C.15 yang belum pernah dibangun. Belum ada penulis; pemilihan EventTypeCode
        // dari DeductionType adalah tanggung jawab BE-FIN-040.
        public DbSet<FinReceiptDeduction> FinReceiptDeductions { get; set; }
        // BE-FIN-074, FIN-DES-087: metadata bukti pembayaran langsung. ProofId pada
        // FinReceivableMovement/FinSupplierPayableMovement MASIH belum ber-FK ke tabel ini — lihat
        // laporan task BE-FIN-074 bagian 7.
        public DbSet<FinTransactionProof> FinTransactionProofs { get; set; }
        // Ayat Silang (Unidentified Payer Receipt / Cross-Entry)
        public DbSet<FinCrossEntry> FinCrossEntries { get; set; }
        public DbSet<FinCrossEntryTransaction> FinCrossEntryTransactions { get; set; }
        public DbSet<FinCrossEntryDocument> FinCrossEntryDocuments { get; set; }
        // BE-FIN-010, FIN-DES-017..019: kotak keluar kejadian Finance -> Accounting (transactional
        // outbox). Migration AddFinanceAccountingOutbox dibuat tangan, belum dijalankan. Worker
        // pengiriman (FIN-DES-020) dan endpoint penerima Accounting belum ada (FIN-CAP-018) — di
        // luar lingkup task ini.
        public DbSet<FinAccountingEventOutbox> FinAccountingEventOutboxes { get; set; }
        public DbSet<FinAccountingEventAttempt> FinAccountingEventAttempts { get; set; }
        // BE-FIN-064, FIN-DES-080, FIN-DES-088: pemetaan akun control dan saldo awal cutover subledger.
        public DbSet<FinSubledgerControlAccountMap> FinSubledgerControlAccountMaps { get; set; }
        public DbSet<FinOpeningBalance> FinOpeningBalances { get; set; }
        // BE-FIN-079, FIN-DES-089/090/093: batch migrasi tagihan lama. Migration AddFinanceOpeningItemMigration
        // dibuat tangan, belum dijalankan — lihat laporan task BE-FIN-079.
        public DbSet<FinOpeningItemBatch> FinOpeningItemBatches { get; set; }
        // BE-FIN-013, FIN-DES-018..020: Kas dan setoran bank. Migration AddFinanceCashManagement.
        public DbSet<FinBankDeposit> FinBankDeposits { get; set; }
        public DbSet<FinDailyCashSnapshot> FinDailyCashSnapshots { get; set; }
        // BE-FIN-058, FIN-DES-081: buku mutasi kas.
        public DbSet<FinCashMovement> FinCashMovements { get; set; }
        // BE-FIN-019, FIN-DES-015 (bagian supplier): utang supplier input manual. Migration
        // AddFinanceSupplierPayable dibuat tangan, belum dijalankan.
        public DbSet<FinSupplierPayable> FinSupplierPayables { get; set; }
        public DbSet<FinSupplierPayableItem> FinSupplierPayableItems { get; set; }
        public DbSet<FinPayableAdjustment> FinPayableAdjustments { get; set; }
        // BE-FIN-058, FIN-DES-079: buku mutasi utang supplier.
        public DbSet<FinSupplierPayableMovement> FinSupplierPayableMovements { get; set; }
        // BE-FIN-020, FIN-DES-015, FIN-DES-026, FIN-DES-027: pembayaran keluar, alokasi utang,
        // serta potongan dan tambahan transfer (FR-FIN-050, FR-FIN-051). Migration AddFinancePayment
        // dibuat tangan, belum dijalankan.
        public DbSet<FinPayment> FinPayments { get; set; }
        public DbSet<FinPaymentAllocation> FinPaymentAllocations { get; set; }
        public DbSet<FinPaymentDeduction> FinPaymentDeductions { get; set; }
        public DbSet<FinPatientRefundRequest> FinPatientRefundRequests { get; set; }
        // BE-FIN-021, FIN-DES-025, FIN-CAP-021: utang jasa tenaga medis (dokter, perawat, praktisi lain).
        // Migration AddFinanceMedicalServicePayable dibuat tangan, belum dijalankan.
        public DbSet<FinMedicalServicePayable> FinMedicalServicePayables { get; set; }
        public DbSet<FinMedicalServicePayableItem> FinMedicalServicePayableItems { get; set; }
        // BE-FIN-148, FIN-DES-145: buku mutasi utang jasa tenaga medis (memenuhi FIN-DES-091).
        // Migration AddFinMedicalServicePayableMovementAndTaxDeductionDetail milik BE-FIN-149, belum dibuat.
        public DbSet<FinMedicalServicePayableMovement> FinMedicalServicePayableMovements { get; set; }
        // BE-FIN-157, FIN-DES-151..154: register setoran pajak (blueprint Finance Revisi 25).
        // Migration AddFinTaxDeposit milik BE-FIN-158, dibuat pemilik — belum ada. Belum dipakai
        // service mana pun sampai BE-FIN-159.
        public DbSet<FinTaxDeposit> FinTaxDeposits { get; set; }
        // BE-FIN-029, FIN-DES-037, FIN-DEC-045/051: PO, Tanda Terima Barang, Tukar Faktur, dan
        // Purchasing Invoice — awal siklus Purchasing/AP. Migration AddPurchasingApRumpun
        // (BE-FIN-031) belum dibuat/dijalankan.
        public DbSet<FinPurchaseOrder> FinPurchaseOrders { get; set; }
        public DbSet<FinPurchaseOrderItem> FinPurchaseOrderItems { get; set; }
        public DbSet<FinGoodsReceipt> FinGoodsReceipts { get; set; }
        public DbSet<FinGoodsReceiptItem> FinGoodsReceiptItems { get; set; }
        public DbSet<FinInvoiceExchange> FinInvoiceExchanges { get; set; }
        public DbSet<FinPurchasingInvoice> FinPurchasingInvoices { get; set; }
        public DbSet<FinPurchasingInvoiceItem> FinPurchasingInvoiceItems { get; set; }
        // BE-FIN-030, FIN-DES-038/040/045/046, FIN-DEC-047/057: Retur Pembelian, Deposit Retur, dan
        // pemakaiannya sebagai sumber dana FinPayment (bentuk REVISI 5, menggantikan rancangan
        // REVISI 4 yang menunjuk PurchasingInvoiceId). Migration AddPurchasingApRumpun (BE-FIN-031)
        // belum dibuat/dijalankan.
        public DbSet<FinSupplierReturn> FinSupplierReturns { get; set; }
        public DbSet<FinSupplierReturnItem> FinSupplierReturnItems { get; set; }
        public DbSet<FinSupplierReturnDeposit> FinSupplierReturnDeposits { get; set; }
        public DbSet<FinSupplierReturnDepositUsage> FinSupplierReturnDepositUsages { get; set; }
        // BE-FIN-051, FIN-DES-006: ledger idempotensi bersama untuk kelima aggregate root
        // Purchasing di atas — menutup gap header Idempotency-Key yang dicatat FE-FIN-008.
        public DbSet<FinPurchasingIdempotencyRecord> FinPurchasingIdempotencyRecords { get; set; }
        // BE-FIN-143 (Revisi 23): penampung data PO/GR dari BLM. Prefix Fin; folder Purchasing.
        public DbSet<FinPurchasingInboundMessage> FinPurchasingInboundMessages { get; set; }
        public DbSet<FinPurchasingSupplierMap> FinPurchasingSupplierMaps { get; set; }
        public DbSet<FinPurchasingSyncConflict> FinPurchasingSyncConflicts { get; set; }
        public DbSet<FinPurchasingExternalCancellation> FinPurchasingExternalCancellations { get; set; }
        public DbSet<FinPettyCashBudget> FinPettyCashBudgets { get; set; }
        public DbSet<FinPettyCashBudgetMovement> FinPettyCashBudgetMovements { get; set; }
        public DbSet<BilPettyCashVoucher> BilPettyCashVouchers { get; set; }
        public DbSet<BilPettyCashVoucherCommand> BilPettyCashVoucherCommands { get; set; }
        public DbSet<BilFolio> BilFolios { get; set; }
        public DbSet<BilChargeLine> BilChargeLines { get; set; }
        public DbSet<BilChargeComponent> BilChargeComponents { get; set; }
        public DbSet<BilProcessingEffect> BilProcessingEffects { get; set; }
        public DbSet<CliClinicalMilestoneFact> CliClinicalMilestoneFacts { get; set; }
        public DbSet<CliDoctorCertificate> CliDoctorCertificates { get; set; }
        public DbSet<CliPhysicianVisit> CliPhysicianVisits { get; set; }

        // BE-RWI-059 / CAP-013. Rencana asuhan keperawatan beserta butir masalahnya. Tabelnya
        // milik ClinicalManagement - RWI-DEC-081 menaruh seluruh tabel dokumentasi klinis rawat
        // inap di sini, bukan di InPatientManagement.
        public DbSet<CliNursingCarePlan> CliNursingCarePlans { get; set; }
        public DbSet<CliNursingCarePlanItem> CliNursingCarePlanItems { get; set; }

        // BE-RWI-060 / AC-CAP013-02. Riwayat versi butir asuhan. Mesin versi, bukan mesin
        // addendum: perubahan rencana asuhan adalah perkembangan klinis, bukan pembetulan
        // kesalahan - RWI-DEC-091.
        public DbSet<CliNursingCarePlanItemRevision> CliNursingCarePlanItemRevisions { get; set; }

        // BE-RWI-061 / CAP-014. Catatan tindakan keperawatan. TrxPatientProcedure sengaja tidak
        // dipakai ulang: ia mewajibkan ConsultationId dan DoctorId, dan melonggarkannya akan
        // melemahkan penjagaan bagi tindakan dokter yang membutuhkan keduanya untuk penagihan.
        public DbSet<CliNursingIntervention> CliNursingInterventions { get; set; }

        // BE-RWI-107 s.d. BE-RWI-121 / migration K1, K3, K5 — keperawatan rawat inap revision 7.
        // Seluruh tabel milik ClinicalManagement (RWI-DEC-081); nol tabel di InPatientManagement.
        public DbSet<CliClinicalInstrument> CliClinicalInstruments { get; set; }
        public DbSet<CliClinicalInstrumentVersion> CliClinicalInstrumentVersions { get; set; }
        public DbSet<CliAssessmentInstrumentResponse> CliAssessmentInstrumentResponses { get; set; }
        public DbSet<CliCaseManagementEvaluation> CliCaseManagementEvaluations { get; set; }
        public DbSet<CliFluidBalanceEntry> CliFluidBalanceEntries { get; set; }

        /// <summary>Serah terima klinis transfer antarunit (<c>BE-RWI-183</c>, kamus data 19.9, migration <c>E7</c>).</summary>
        public DbSet<CliTransferHandover> CliTransferHandovers { get; set; }
        public DbSet<CliFluidBalanceEntryRevision> CliFluidBalanceEntryRevisions { get; set; }
        public DbSet<CliBloodGlucoseReading> CliBloodGlucoseReadings { get; set; }
        public DbSet<CliBloodGlucoseReadingRevision> CliBloodGlucoseReadingRevisions { get; set; }
        public DbSet<CliDailyObservation> CliDailyObservations { get; set; }
        public DbSet<CliDailyObservationRevision> CliDailyObservationRevisions { get; set; }
        public DbSet<CliNursingShift> CliNursingShifts { get; set; }

        // Finishing Rawat Inap keperawatan K9 (BE-RWI-165, BE-RWI-168, BE-RWI-169, BE-RWI-170).
        public DbSet<CliWsdDrain> CliWsdDrains { get; set; }
        public DbSet<CliWsdReading> CliWsdReadings { get; set; }
        public DbSet<CliSurgicalSiteSurveillance> CliSurgicalSiteSurveillances { get; set; }
        public DbSet<CliSurgicalSiteSurveillanceEntry> CliSurgicalSiteSurveillanceEntries { get; set; }
        public DbSet<CliSurgicalSiteSurveillanceEntryRevision> CliSurgicalSiteSurveillanceEntryRevisions { get; set; }
        public DbSet<CliTransfusionMonitoring> CliTransfusionMonitorings { get; set; }
        public DbSet<CliTransfusionMonitoringPoint> CliTransfusionMonitoringPoints { get; set; }
        public DbSet<CliTransfusionReaction> CliTransfusionReactions { get; set; }

        public DbSet<MstProcedure> MstProcedures { get; set; }

        // Data induk perujuk (LAB-DEC-035, BE-EXT-02). Global: Laboratorium, Rawat
        // Jalan, dan IGD sama-sama menerima pasien rujukan.
        public DbSet<MstReferralInstitution> MstReferralInstitutions { get; set; }

        public DbSet<MstReferralDoctor> MstReferralDoctors { get; set; }

        // Histori perjanjian kerja sama fasilitas perujuk mitra (DEC-FRJ-001).
        public DbSet<MstReferralInstitutionAgreement> MstReferralInstitutionAgreements { get; set; }
        public DbSet<MstDiagnosisChapter> MstDiagnosisChapters { get; set; }
        public DbSet<MstDiagnosis> MstDiagnoses { get; set; }
        public DbSet<MstDiagnosisGroup> MstDiagnosisGroups { get; set; }

        // Master Data 3S Asuhan Keperawatan: Standar Diagnosis (SDKI), Luaran (SLKI), dan Intervensi (SIKI)
        public DbSet<MstNursingDiagnosisGroup> MstNursingDiagnosisGroups { get; set; }
        public DbSet<MstNursingDiagnosis> MstNursingDiagnoses { get; set; }
        public DbSet<MstNursingDiagnosisEtiology> MstNursingDiagnosisEtiologies { get; set; }
        public DbSet<MstNursingDiagnosisOutcome> MstNursingDiagnosisOutcomes { get; set; }
        public DbSet<MstNursingDiagnosisIntervention> MstNursingDiagnosisInterventions { get; set; }
        public DbSet<MstDailyNursingAction> MstDailyNursingActions { get; set; }
        public DbSet<MstMeasurement> MstMeasurements { get; set; }
        public DbSet<MstMeasurementConversion> MstMeasurementConversions { get; set; }
        public DbSet<MstDrugUnitConversion> MstDrugUnitConversions { get; set; }
        public DbSet<MstDrugStorageLocation> MstDrugStorageLocations { get; set; }

        // Master Data Farmasi & Lokasi Persediaan (requirement analis ClickUp, 2026-12-01). Tabelnya menunggu
        // migrasi oleh pihak berwenang (rencana: docs/module-blueprints/logistik/master-inventory-finishing).
        public DbSet<MstGeneric> MstGenerics { get; set; }
        public DbSet<MstCategoryType> MstCategoryTypes { get; set; }
        public DbSet<MstMedicalItem> MstMedicalItems { get; set; }
        public DbSet<MstGeneralItem> MstGeneralItems { get; set; }
        public DbSet<MstMedicalItemCategory> MstMedicalItemCategories { get; set; }
        public DbSet<MstGeneralItemCategory> MstGeneralItemCategories { get; set; }
        public DbSet<MstManufacturer> MstManufacturers { get; set; }
        public DbSet<MstDosageForm> MstDosageForms { get; set; }
        public DbSet<MstCompoundingInstruction> MstCompoundingInstructions { get; set; }
        public DbSet<MstMedicationRoute> MstMedicationRoutes { get; set; }
        public DbSet<MstDrugGeneric> MstDrugGenerics { get; set; }
        public DbSet<MstDrugMedicationRoute> MstDrugMedicationRoutes { get; set; }
        public DbSet<MstDrugStockPolicy> MstDrugStockPolicies { get; set; }
        public DbSet<MstDrugCategory> MstDrugCategories { get; set; }
        public DbSet<MstDrug> MstDrugs { get; set; }
        public DbSet<MstInsuranceCoverageRule> MstInsuranceCoverageRules { get; set; }
        public DbSet<MstCompanyGuarantorCoverageRule> MstCompanyGuarantorCoverageRules { get; set; }
        public DbSet<MstInsuranceTariff> MstInsuranceTariffs { get; set; }
        public DbSet<MstDoctorSchedule> MstDoctorSchedules { get; set; }
        public DbSet<MstDoctorServiceRule> MstDoctorServiceRules { get; set; }
        public DbSet<MstInpatientSetting> MstInpatientSettings { get; set; }

        /// <summary>
        /// Kebijakan batas waktu penyelesaian pengkajian, berversi lewat periode berlaku —
        /// <c>BE-RWI-055</c>. Selama kosong, tidak satu pun pengkajian dinyatakan terlambat.
        /// </summary>
        public DbSet<MstClinicalAssessmentPolicy> MstClinicalAssessmentPolicies { get; set; }

        public DbSet<MstInpatientClearanceItem> MstInpatientClearanceItems { get; set; }

        /// <summary>
        /// Master butir persiapan bedah — episode-rawat-inap kontrak 0.10.0 kamus data 19.7
        /// (<c>BE-RWI-172</c>, migration <c>E4</c>).
        /// </summary>
        public DbSet<MstSurgicalPreparationItem> MstSurgicalPreparationItems { get; set; }
        public DbSet<InpEpisode> InpEpisodes { get; set; }
        public DbSet<InpDoctorAssignment> InpDoctorAssignments { get; set; }
        public DbSet<InpNurseAssignment> InpNurseAssignments { get; set; }
        public DbSet<InpBedReservation> InpBedReservations { get; set; }
        public DbSet<InpBedPlacement> InpBedPlacements { get; set; }
        public DbSet<InpBedReadiness> InpBedReadinesses { get; set; }
        public DbSet<InpBedCleaningAttempt> InpBedCleaningAttempts { get; set; }
        public DbSet<InpBedLifecycleEvent> InpBedLifecycleEvents { get; set; }
        public DbSet<InpBedOperationReceipt> InpBedOperationReceipts { get; set; }
        public DbSet<InpDischargeSummary> InpDischargeSummaries { get; set; }
        public DbSet<InpDischargeSummaryRevision> InpDischargeSummaryRevisions { get; set; }
        public DbSet<InpClearanceMark> InpClearanceMarks { get; set; }
        public DbSet<InpFinancialClearance> InpFinancialClearances { get; set; }
        public DbSet<InpStatusHistory> InpStatusHistories { get; set; }

        /// <summary>Riwayat append-only High/Low Dependency (<c>BE-RWI-234</c>, kamus data 22.2.5, migration <c>M-DNH-2</c>).</summary>
        public DbSet<InpCareDependencyHistory> InpCareDependencyHistories { get; set; }
        public DbSet<InpCorrectionSession> InpCorrectionSessions { get; set; }
        public DbSet<InpIntegrationOutbox> InpIntegrationOutboxes { get; set; }
        public DbSet<BilInvoiceEncounterLink> BilInvoiceEncounterLinks { get; set; }
        public DbSet<BilSupersededItemReview> BilSupersededItemReviews { get; set; }

        /// <summary>Permintaan admisi dari kamar pulih (<c>BE-RWI-181</c>, kamus data 19.8, migration <c>E6</c>).</summary>
        public DbSet<InpAdmissionReferral> InpAdmissionReferrals { get; set; }

        // Workspace PPRI — dokumen admisi dan log cetak (BE-RWI-192, kamus data 20.2–20.13,
        // migration E10). Seluruhnya milik InPatientManagement (RWI-DEC-228).
        public DbSet<InpAdmissionDocument> InpAdmissionDocuments { get; set; }
        public DbSet<InpAdmissionDocumentSignature> InpAdmissionDocumentSignatures { get; set; }
        public DbSet<InpAdmissionDocumentParty> InpAdmissionDocumentParties { get; set; }
        public DbSet<InpAdmissionHandoverItem> InpAdmissionHandoverItems { get; set; }
        public DbSet<InpAdmissionPrivacyRequest> InpAdmissionPrivacyRequests { get; set; }
        public DbSet<InpAdmissionPrivacyEntry> InpAdmissionPrivacyEntries { get; set; }
        public DbSet<InpAdmissionBeliefItem> InpAdmissionBeliefItems { get; set; }
        public DbSet<InpAdmissionCostDifferenceStatement> InpAdmissionCostDifferenceStatements { get; set; }
        public DbSet<InpAdmissionDepositStatement> InpAdmissionDepositStatements { get; set; }
        public DbSet<InpAdmissionPrintLog> InpAdmissionPrintLogs { get; set; }
        public DbSet<TrxKioskScanSession> TrxKioskScanSessions { get; set; }
        public DbSet<RegPatientEncounter> RegPatientEncounters { get; set; }
        public DbSet<RegPatientEncounterGuarantor> RegPatientEncounterGuarantors { get; set; }
        public DbSet<RegQueue> RegQueues { get; set; }
        // rawat-jalan Amendment RP (BE-RJP-005) — Reservasi Pasien Prioritas.
        public DbSet<RegPriorityReservation> RegPriorityReservations { get; set; }
        public DbSet<RegPriorityReservationHistory> RegPriorityReservationHistories { get; set; }
        // kiosk Amendment PO (BE-KSK-PO-001) — Pendaftaran Pasien Online.
        public DbSet<RegOnlineRegistration> RegOnlineRegistrations { get; set; }
        public DbSet<RegOnlineRegistrationReferralDocument> RegOnlineRegistrationReferralDocuments { get; set; }
        public DbSet<RegOnlineRegistrationHistory> RegOnlineRegistrationHistories { get; set; }
        // rawat-jalan Cetak Antrean Admisi v1.1 — tiket antrean admisi anonim dari kiosk.
        public DbSet<RegAdmissionTicket> RegAdmissionTickets { get; set; }
        public DbSet<RegAdmissionTicketHistory> RegAdmissionTicketHistories { get; set; }
        public DbSet<RegEncounterReferral> RegEncounterReferrals { get; set; }
        public DbSet<RegEncounterReferralDocument> RegEncounterReferralDocuments { get; set; }
        public DbSet<RegEncounterReferralRevision> RegEncounterReferralRevisions { get; set; }
        // rawat-jalan RJ-REG-REV-BE-007 — General Consent pendaftaran pasien baru.
        public DbSet<RegPatientGeneralConsent> RegPatientGeneralConsents { get; set; }
        public DbSet<TrxPatientAssessment> TrxPatientAssessments { get; set; }
        public DbSet<TrxDoctorConsultation> TrxDoctorConsultations { get; set; }
        public DbSet<TrxPatientDiagnosis> TrxPatientDiagnoses { get; set; }
        public DbSet<TrxPatientProcedure> TrxPatientProcedures { get; set; }
        public DbSet<TrxPatientAllergy> TrxPatientAllergies { get; set; }

        public DbSet<TrxNosocomialInfection> TrxNosocomialInfections { get; set; }
        public DbSet<TrxPatientMedicalHistory> TrxPatientMedicalHistories { get; set; }
        public DbSet<TrxPatientFamilyHistory> TrxPatientFamilyHistories { get; set; }
        public DbSet<TrxPatientVitalSign> TrxPatientVitalSigns { get; set; }
        public DbSet<TrxPatientClinicalDocument> TrxPatientClinicalDocuments { get; set; }
        public DbSet<TrxPatientConsent> TrxPatientConsents { get; set; }
        public DbSet<TrxMedicalCertificate> TrxMedicalCertificates { get; set; }
        public DbSet<TrxClinicalNoteAttachment> TrxClinicalNoteAttachments { get; set; }
        public DbSet<TrxPatientIntegratedProgressNote> TrxPatientIntegratedProgressNotes { get; set; }
        public DbSet<PhmStockRequest> PhmStockRequests { get; set; }
        public DbSet<PhmStockRequestItem> PhmStockRequestItems { get; set; }
        public DbSet<PhmStockRequestHistory> PhmStockRequestHistories { get; set; }

        // Salinan keadaan finansial resep menurut Billing (PHA-DES-001). Bukan sumber kebenaran.
        public DbSet<PhmPrescriptionFinancialProjection> PhmPrescriptionFinancialProjections { get; set; }

        public DbSet<PhmDrugBatch> PhmDrugBatches { get; set; }
        public DbSet<PhmDrugStockBalance> PhmDrugStockBalances { get; set; }
        public DbSet<PhmDrugStockMutation> PhmDrugStockMutations { get; set; }

        // Stock Opname Logistik (FIN-LGS-091). Tabelnya menunggu migrasi oleh pihak berwenang;
        // sebelum itu layanan menjawab BLOCKED_SCHEMA (PHM039), bukan galat basis data mentah.
        public DbSet<PhmStockOpname> PhmStockOpnames { get; set; }
        public DbSet<PhmStockOpnameLine> PhmStockOpnameLines { get; set; }

        public DbSet<PhmDrugReturn> PhmDrugReturns { get; set; }
        public DbSet<PhmDrugReturnItem> PhmDrugReturnItems { get; set; }
        public DbSet<PhmDrugReturnHistory> PhmDrugReturnHistories { get; set; }

        public DbSet<PhmDrugUsage> PhmDrugUsages { get; set; }
        public DbSet<PhmDrugUsageItem> PhmDrugUsageItems { get; set; }
        public DbSet<PhmDrugUsageAllocation> PhmDrugUsageAllocations { get; set; }

        public DbSet<PhmStockTransfer> PhmStockTransfers { get; set; }
        public DbSet<PhmStockTransferItem> PhmStockTransferItems { get; set; }
        public DbSet<PhmStockTransferAllocation> PhmStockTransferAllocations { get; set; }
        public DbSet<PhmStockTransferHistory> PhmStockTransferHistories { get; set; }

        public DbSet<PhmPrescription> PhmPrescriptions { get; set; }
        public DbSet<PhmPrescriptionItem> PhmPrescriptionItems { get; set; }

        // BE-RWI-101 / migration R5 — rekonsiliasi obat bawaan, milik PharmacyManagement (RWI-DEC-132).
        public DbSet<PhmMedicationReconciliationItem> PhmMedicationReconciliationItems { get; set; }
        public DbSet<PhmMedicationReconciliationDecision> PhmMedicationReconciliationDecisions { get; set; }

        // BE-RWI-102 dan BE-RWI-103 / migration R6 — sliding scale milik PharmacyManagement (RWI-DEC-147).
        public DbSet<PhmSlidingScaleTemplate> PhmSlidingScaleTemplates { get; set; }
        public DbSet<PhmSlidingScaleTemplateVersion> PhmSlidingScaleTemplateVersions { get; set; }
        public DbSet<PhmSlidingScaleRange> PhmSlidingScaleRanges { get; set; }
        public DbSet<PhmSlidingScaleOrder> PhmSlidingScaleOrders { get; set; }
        public DbSet<PhmSlidingScaleOrderVersion> PhmSlidingScaleOrderVersions { get; set; }

        // BE-RWI-114 s.d. BE-RWI-123 / migration K4 dan K7 — MAR dan pelaksanaan sliding scale milik
        // PharmacyManagement (RWI-DEC-117, RWI-DEC-147).
        public DbSet<PhmMedicationAdministration> PhmMedicationAdministrations { get; set; }
        public DbSet<PhmMedicationAdministrationRevision> PhmMedicationAdministrationRevisions { get; set; }
        public DbSet<PhmMedicationScheduleTime> PhmMedicationScheduleTimes { get; set; }
        public DbSet<PhmMedicationAdministrationSetting> PhmMedicationAdministrationSettings { get; set; }
        public DbSet<PhmSlidingScaleExecution> PhmSlidingScaleExecutions { get; set; }
        public DbSet<PhmPrescriptionCompound> PhmPrescriptionCompounds { get; set; }
        public DbSet<PhmPrescriptionCompoundItem> PhmPrescriptionCompoundItems { get; set; }
        public DbSet<PhmPrescriptionCompoundInstruction> PhmPrescriptionCompoundInstructions { get; set; }
        public DbSet<PhmPrescriptionTemplateCompoundInstruction> PhmPrescriptionTemplateCompoundInstructions { get; set; }
        public DbSet<MstPrescriptionTemplate> MstPrescriptionTemplates { get; set; }
        public DbSet<MstPrescriptionTemplateItem> MstPrescriptionTemplateItems { get; set; }
        public DbSet<MstPrescriptionTemplateCompound> MstPrescriptionTemplateCompounds { get; set; }
        public DbSet<MstPrescriptionTemplateCompoundItem> MstPrescriptionTemplateCompoundItems { get; set; }
        public DbSet<MstPrescriptionReviewCriterion> MstPrescriptionReviewCriterions { get; set; }
        public DbSet<TrxPrescriptionReviewItem> TrxPrescriptionReviewItems { get; set; }
        public DbSet<TrxPrescriptionReview> TrxPrescriptionReviews { get; set; }
        public DbSet<TrxPrescriptionPreparation> TrxPrescriptionPreparations { get; set; }
        public DbSet<TrxPrescriptionPreparationItem> TrxPrescriptionPreparationItems { get; set; }
        public DbSet<TrxPrescriptionFinalCheck> TrxPrescriptionFinalChecks { get; set; }
        public DbSet<TrxPrescriptionFinalCheckItem> TrxPrescriptionFinalCheckItems { get; set; }
        public DbSet<TrxPrescriptionDrugSubstitution> TrxPrescriptionDrugSubstitutions { get; set; }

        /// <summary>Penahanan stok milik resep — <c>PHA-DEC-066</c>.</summary>
        public DbSet<PhmPrescriptionStockReservation> PhmPrescriptionStockReservations { get; set; }
        public DbSet<TrxPrescriptionClarification> TrxPrescriptionClarifications { get; set; }
        public DbSet<MstDiagnosisDrugRecommendation> MstDiagnosisDrugRecommendations { get; set; }
        public DbSet<MstDiagnosisEducationRecommendation> MstDiagnosisEducationRecommendations { get; set; }
        public DbSet<MstDiagnosisProcedureRecommendation> MstDiagnosisProcedureRecommendations { get; set; }
        public DbSet<MstDrugSupplier> MstDrugSuppliers { get; set; }
        public DbSet<MstSupplier> MstSuppliers { get; set; }

        public DbSet<MstNurseStationClusterStaffClinic> MstNurseStationClusterStaffClinics { get; set; }


        #region HEALTH SERVICE - Laboratory Management

        public DbSet<LabOrder> LabOrders { get; set; }

        public DbSet<LabSpecimen> LabSpecimens { get; set; }

        public DbSet<LabExamination> LabExaminations { get; set; }

        public DbSet<LabOrderedProcedure> LabOrderedProcedures { get; set; }

        public DbSet<LabTransitionHistory> LabTransitionHistories { get; set; }

        public DbSet<LabOrderReschedule> LabOrderReschedules { get; set; }

        // BE-LAB-104 (S17-1): AGG-LAB-04 Dokumen Hasil untuk Pasien dan dua setelan penyerahan.
        public DbSet<LabPatientResultDocument> LabPatientResultDocuments { get; set; }

        public DbSet<LabPatientResultVersion> LabPatientResultVersions { get; set; }

        public DbSet<LabPatientResultApproval> LabPatientResultApprovals { get; set; }

        public DbSet<LabPatientResultDelivery> LabPatientResultDeliveries { get; set; }

        public DbSet<LabPatientDeliveryActivation> LabPatientDeliveryActivations { get; set; }

        public DbSet<LabSensitiveProcedure> LabSensitiveProcedures { get; set; }

        public DbSet<MstLabRejectionReason> MstLabRejectionReasons { get; set; }

        public DbSet<LabSpecimenType> LabSpecimenTypes { get; set; }

        public DbSet<LabValueBound> LabValueBounds { get; set; }

        public DbSet<LabValueOption> LabValueOptions { get; set; }

        public DbSet<LabValueBoundChangeRequest> LabValueBoundChangeRequests { get; set; }

        public DbSet<LabValueBoundHistory> LabValueBoundHistories { get; set; }

        public DbSet<LabPathologyCategory> LabPathologyCategories { get; set; }

        public DbSet<LabPathologyParameter> LabPathologyParameters { get; set; }

        public DbSet<LabPathologyParameterCategory> LabPathologyParameterCategories { get; set; }

        public DbSet<LabProcedurePathologyCategory> LabProcedurePathologyCategories { get; set; }

        public DbSet<LabPathologyReport> LabPathologyReports { get; set; }

        public DbSet<LabPathologyReportValue> LabPathologyReportValues { get; set; }

        public DbSet<LabPathologyOrderContext> LabPathologyOrderContexts { get; set; }

        public DbSet<LabOrganism> LabOrganisms { get; set; }

        public DbSet<LabAntibiotic> LabAntibiotics { get; set; }

        public DbSet<LabMicrobiologyIsolate> LabMicrobiologyIsolates { get; set; }

        public DbSet<LabIsolateSusceptibility> LabIsolateSusceptibilities { get; set; }

        public DbSet<LabSusceptibilityBreakpoint> LabSusceptibilityBreakpoints { get; set; }

        public DbSet<LabProcedureMicrobiologyProfile> LabProcedureMicrobiologyProfiles { get; set; }

        public DbSet<LabSpecimenDetailType> LabSpecimenDetailTypes { get; set; }

        public DbSet<LabSpecimenDetail> LabSpecimenDetails { get; set; }

        public DbSet<LabMicrobiologyCriticalRule> LabMicrobiologyCriticalRules { get; set; }

        public DbSet<LabFieldChangeLog> LabFieldChangeLogs { get; set; }

        public DbSet<LabDisciplineSetting> LabDisciplineSettings { get; set; }

        public DbSet<LabResultCorrectionReason> LabResultCorrectionReasons { get; set; }

        public DbSet<LabFourEyesExceptionReason> LabFourEyesExceptionReasons { get; set; }

        // BE-LAB-113 (S5): AGG-LAB-05 Kejadian Kritis dan nilai keselamatan berpengajuan.
        public DbSet<LabCriticalEvent> LabCriticalEvents { get; set; }

        public DbSet<LabCriticalEventLevel> LabCriticalEventLevels { get; set; }

        public DbSet<LabCriticalNotificationAttempt> LabCriticalNotificationAttempts { get; set; }

        public DbSet<LabCriticalReadBackReport> LabCriticalReadBackReports { get; set; }

        public DbSet<LabCriticalReadBackAddendum> LabCriticalReadBackAddenda { get; set; }

        public DbSet<LabCriticalEscalation> LabCriticalEscalations { get; set; }

        public DbSet<LabCriticalSlaVersion> LabCriticalSlaVersions { get; set; }

        public DbSet<LabCriticalSlaLevel> LabCriticalSlaLevels { get; set; }

        public DbSet<LabCriticalSlaRecipient> LabCriticalSlaRecipients { get; set; }

        public DbSet<LabPathologyCriticalCondition> LabPathologyCriticalConditions { get; set; }

        public DbSet<LabPathologyReportCriticalCondition> LabPathologyReportCriticalConditions { get; set; }

        #endregion

        #region HEALTH SERVICE - Radiology Management

        public DbSet<MstRadModality> MstRadModalities { get; set; }

        public DbSet<MstRadSafetyRequirement> MstRadSafetyRequirements { get; set; }

        public DbSet<MstRadModalitySafetyRule> MstRadModalitySafetyRules { get; set; }

        public DbSet<RadOrder> RadOrders { get; set; }

        public DbSet<RadStudy> RadStudies { get; set; }

        public DbSet<RadStudySafetyCheck> RadStudySafetyChecks { get; set; }

        public DbSet<RadAcquisitionConsumption> RadAcquisitionConsumptions { get; set; }

        public DbSet<RadOrderImage> RadOrderImages { get; set; }

        public DbSet<RadReportTemplate> RadReportTemplates { get; set; }

        public DbSet<RadTransitionHistory> RadTransitionHistories { get; set; }

        public DbSet<RadReport> RadReports { get; set; }

        public DbSet<RadReportVersion> RadReportVersions { get; set; }

        #endregion

        #region HEALTH SERVICE - Emergency Installation Management

        #region master
        public DbSet<EmgTriageLevel> EmgTriageLevels { get; set; }
        public DbSet<EmgTriageIndicator> EmgTriageIndicators { get; set; }
        public DbSet<EmgArrivalMode> EmgArrivalModes { get; set; }
        public DbSet<EmgCaseType> EmgCaseTypes { get; set; }
        public DbSet<EmgDispositionType> EmgDispositionTypes { get; set; }
        public DbSet<EmgSetting> EmgSettings { get; set; }
        #endregion

        #region transaction
        public DbSet<EmgVisit> EmgVisits { get; set; }
        public DbSet<EmgDoctorAssignment> EmgDoctorAssignments { get; set; }
        public DbSet<EmgTriage> EmgTriages { get; set; }
        public DbSet<EmgTriageDetail> EmgTriageDetails { get; set; }
        public DbSet<EmgResuscitation> EmgResuscitations { get; set; }
        public DbSet<EmgObservation> EmgObservations { get; set; }
        public DbSet<EmgObservationDetail> EmgObservationDetails { get; set; }
        public DbSet<EmgProcedureDetail> EmgProcedureDetails { get; set; }
        public DbSet<EmgDisposition> EmgDispositions { get; set; }
        public DbSet<EmgDeparture> EmgDepartures { get; set; }
        public DbSet<EmgDepartureEvent> EmgDepartureEvents { get; set; }
        public DbSet<EmgHandoverOrderItem> EmgHandoverOrderItems { get; set; }
        public DbSet<EmgEncounterReconciliationRun> EmgEncounterReconciliationRuns { get; set; }
        public DbSet<EmgEncounterReconciliationItem> EmgEncounterReconciliationItems { get; set; }
        public DbSet<EmgDuplicateEpisodeOverride> EmgDuplicateEpisodeOverrides { get; set; }
        public DbSet<EmgAdmissionRequest> EmgAdmissionRequests { get; set; }
        public DbSet<EmgAdmissionRequestEvent> EmgAdmissionRequestEvents { get; set; }
        public DbSet<EmgPreArrivalReservation> EmgPreArrivalReservations { get; set; }
        public DbSet<EmgPreArrivalAmbulancePlan> EmgPreArrivalAmbulancePlans { get; set; }
        #endregion

        #endregion

        #region HEALTH SERVICE - Nutrition Management

        public DbSet<GziNutritionOrder> GziNutritionOrders { get; set; }
        public DbSet<GziNutritionCareRecord> GziNutritionCareRecords { get; set; }
        public DbSet<GziNutritionOrderHistory> GziNutritionOrderHistories { get; set; }
        public DbSet<GziDietType> GziDietTypes { get; set; }
        public DbSet<GziFoodForm> GziFoodForms { get; set; }
        public DbSet<GziMealSchedule> GziMealSchedules { get; set; }
        public DbSet<GziPatientDiet> GziPatientDiets { get; set; }
        public DbSet<GziProductionBatch> GziProductionBatches { get; set; }
        public DbSet<GziProductionBatchDetail> GziProductionBatchDetails { get; set; }
        public DbSet<GziMealDelivery> GziMealDeliveries { get; set; }
        public DbSet<GziNutritionDiagnosisDomain> GziNutritionDiagnosisDomains { get; set; }
        public DbSet<GziNutritionDiagnosis> GziNutritionDiagnoses { get; set; }
        public DbSet<GziNutritionCareRecordDiagnosis> GziNutritionCareRecordDiagnoses { get; set; }
        public DbSet<GziNutritionParameter> GziNutritionParameters { get; set; }
        public DbSet<GziNutritionFormula> GziNutritionFormulas { get; set; }
        public DbSet<GziNutritionRequirement> GziNutritionRequirements { get; set; }
        public DbSet<GziNutritionRequirementItem> GziNutritionRequirementItems { get; set; }

        #endregion

        #region HEALTH SERVICE - Operating Room Management

        public DbSet<OprCase> OprCases { get; set; }
        public DbSet<OprCaseProcedure> OprCaseProcedures { get; set; }
        public DbSet<OprSchedule> OprSchedules { get; set; }
        public DbSet<OprTeamMember> OprTeamMembers { get; set; }
        public DbSet<OprSafetyChecklist> OprSafetyChecklists { get; set; }
        public DbSet<OprExecutionRecord> OprExecutionRecords { get; set; }
        public DbSet<OprExecutionAddendum> OprExecutionAddenda { get; set; }
        public DbSet<OprAnesthesiaRecord> OprAnesthesiaRecords { get; set; }
        public DbSet<OprMaterialUsage> OprMaterialUsages { get; set; }
        public DbSet<OprRecovery> OprRecoveries { get; set; }
        public DbSet<OprHandover> OprHandovers { get; set; }
        public DbSet<OprStatusHistory> OprStatusHistories { get; set; }
        public DbSet<OprIntegrationDelivery> OprIntegrationDeliveries { get; set; }
        public DbSet<PhmPrescriptionCopy> PhmPrescriptionCopies { get; set; }
        public DbSet<PhmPrescriptionCopyItem> PhmPrescriptionCopyItems { get; set; }

        public DbSet<OprStockSource> OprStockSources { get; set; }
        public DbSet<OprBirthEvent> OprBirthEvents { get; set; }

        // BE-RWI-176: Catatan Pra-Operasi bangsal berversi (kamus data 19.4 s.d. 19.6, migration E5).
        public DbSet<OprWardPreOpNote> OprWardPreOpNotes { get; set; }
        public DbSet<OprWardPreOpItem> OprWardPreOpItems { get; set; }
        public DbSet<OprWardPreOpSiteMark> OprWardPreOpSiteMarks { get; set; }

        #endregion

        #region MEDICAL RECORD MANAGEMENT
        public DbSet<MrcClinicalDocumentIntegrity> MrcClinicalDocumentIntegrities { get; set; }
        public DbSet<MrcClinicalNoteAddendum> MrcClinicalNoteAddendums { get; set; }
        public DbSet<MrcClinicalNoteAuthorDelegation> MrcClinicalNoteAuthorDelegations { get; set; }
        public DbSet<MrcAccessLog> MrcAccessLogs { get; set; }
        public DbSet<MstMedicalRecordAccessPurpose> MstMedicalRecordAccessPurposes { get; set; }
        public DbSet<MrcEncounterClinicalClosure> MrcEncounterClinicalClosures { get; set; }
        public DbSet<MrcEncounterCompletenessAssessment> MrcEncounterCompletenessAssessments { get; set; }
        public DbSet<MstMedicalRecordCompletenessProfile> MstMedicalRecordCompletenessProfiles { get; set; }
        public DbSet<MstMedicalRecordCompletenessProfileItem> MstMedicalRecordCompletenessProfileItems { get; set; }
        #endregion MEDICAL RECORD MANAGEMENT

        #region BLOOD BANK MANAGEMENT
        public DbSet<MstBloodComponent> MstBloodComponents { get; set; }
        public DbSet<MstBloodStorageLocation> MstBloodStorageLocations { get; set; }
        public DbSet<MstBloodBankReason> MstBloodBankReasons { get; set; }

        public DbSet<BbkBloodGroupExam> BbkBloodGroupExams { get; set; }
        public DbSet<BbkBloodGroupSample> BbkBloodGroupSamples { get; set; }
        public DbSet<BbkBloodGroupConflictResolution> BbkBloodGroupConflictResolutions { get; set; }

        public DbSet<BbkBloodOrder> BbkBloodOrders { get; set; }
        public DbSet<BbkBloodOrderLine> BbkBloodOrderLines { get; set; }
        public DbSet<BbkTransitionHistory> BbkTransitionHistories { get; set; }

        public DbSet<BbkProviderRequest> BbkProviderRequests { get; set; }
        public DbSet<BbkBloodUnitReceipt> BbkBloodUnitReceipts { get; set; }
        public DbSet<BbkBloodUnit> BbkBloodUnits { get; set; }
        public DbSet<BbkBloodBankProcedure> BbkBloodBankProcedures { get; set; }
        public DbSet<BbkBloodUnitPlacement> BbkBloodUnitPlacements { get; set; }
        public DbSet<BbkBloodUnitAllocation> BbkBloodUnitAllocations { get; set; }
        public DbSet<BbkCompatibilityEvidence> BbkCompatibilityEvidences { get; set; }
        public DbSet<BbkEmergencyAuthorization> BbkEmergencyAuthorizations { get; set; }
        public DbSet<BbkIssuanceCorrection> BbkIssuanceCorrections { get; set; }

        // Kotak masuk reaksi transfusi dari bangsal (BE-RWI-171, migration K11).
        public DbSet<BbkTransfusionReactionNotice> BbkTransfusionReactionNotices { get; set; }
        #endregion BLOOD BANK MANAGEMENT

        #region HEMODIALYSIS MANAGEMENT
        // HMD-BP-001, BE-HMD-01. 22 tabel Hmd* milik modul Hemodialisa (registry Hmd / ACTIVE,
        // HMD-DEC-007). Master milik modul — mesin, station, butir checklist, butir kesiapan, dan
        // pengaturan unit — sengaja berprefix Hmd, bukan Mst.
        public DbSet<HmdOrder> HmdOrders { get; set; }
        public DbSet<HmdEpisode> HmdEpisodes { get; set; }
        public DbSet<HmdEligibilityAssessment> HmdEligibilityAssessments { get; set; }
        public DbSet<HmdVascularAccess> HmdVascularAccesses { get; set; }
        public DbSet<HmdSerologyReview> HmdSerologyReviews { get; set; }
        public DbSet<HmdIsolationDecision> HmdIsolationDecisions { get; set; }
        public DbSet<HmdPrescription> HmdPrescriptions { get; set; }
        public DbSet<HmdSession> HmdSessions { get; set; }
        public DbSet<HmdSessionChecklist> HmdSessionChecklists { get; set; }
        public DbSet<HmdSessionAssessment> HmdSessionAssessments { get; set; }
        public DbSet<HmdSessionObservation> HmdSessionObservations { get; set; }
        public DbSet<HmdSessionMedication> HmdSessionMedications { get; set; }
        public DbSet<HmdSessionComplication> HmdSessionComplications { get; set; }
        public DbSet<HmdSessionStaffAssignment> HmdSessionStaffAssignments { get; set; }
        public DbSet<HmdMachine> HmdMachines { get; set; }
        public DbSet<HmdMachineStatusHistory> HmdMachineStatusHistories { get; set; }
        public DbSet<HmdStation> HmdStations { get; set; }
        public DbSet<HmdChecklistItem> HmdChecklistItems { get; set; }
        public DbSet<HmdReadinessItem> HmdReadinessItems { get; set; }
        public DbSet<HmdUnitReadiness> HmdUnitReadinesses { get; set; }
        public DbSet<HmdUnitReadinessDetail> HmdUnitReadinessDetails { get; set; }
        public DbSet<HmdSetting> HmdSettings { get; set; }
        #endregion HEMODIALYSIS MANAGEMENT

        #region REHABILITATION MANAGEMENT
        // RHB-BP-001, BE-RHB-001. 20 tabel Rhb* milik modul Rehab Medik (registry Rhb / ACTIVE,
        // RHB-DEC-014). Pasien, kunjungan, tindakan bertarif, instrumen, serta keutuhan dokumen
        // tetap milik modul pemiliknya; konfigurasi disiplin sengaja berprefix Rhb, bukan Mst.
        public DbSet<RhbRequest> RhbRequests { get; set; }
        public DbSet<RhbRequestDiscipline> RhbRequestDisciplines { get; set; }
        public DbSet<RhbEpisode> RhbEpisodes { get; set; }
        public DbSet<RhbEpisodeDiscipline> RhbEpisodeDisciplines { get; set; }
        public DbSet<RhbAssessment> RhbAssessments { get; set; }
        public DbSet<RhbMeasurement> RhbMeasurements { get; set; }
        public DbSet<RhbGoal> RhbGoals { get; set; }
        public DbSet<RhbProgram> RhbPrograms { get; set; }
        public DbSet<RhbProgramIntervention> RhbProgramInterventions { get; set; }
        public DbSet<RhbProgramGoal> RhbProgramGoals { get; set; }
        public DbSet<RhbEducationRecord> RhbEducationRecords { get; set; }
        public DbSet<RhbSession> RhbSessions { get; set; }
        public DbSet<RhbSessionIntervention> RhbSessionInterventions { get; set; }
        public DbSet<RhbProgressReview> RhbProgressReviews { get; set; }
        public DbSet<RhbGoalReview> RhbGoalReviews { get; set; }
        public DbSet<RhbDischargeSummary> RhbDischargeSummaries { get; set; }
        public DbSet<RhbStatusHistory> RhbStatusHistories { get; set; }
        public DbSet<RhbDiscipline> RhbDisciplines { get; set; }
        public DbSet<RhbDisciplineProcedure> RhbDisciplineProcedures { get; set; }
        public DbSet<RhbDisciplineInstrument> RhbDisciplineInstruments { get; set; }

        // Pengadaan Barang & Jasa (PBJ-BP-001, prefix Prc — PBJ-DEC-035). BE-PBJ-002: riwayat dokumen bersama.
        public DbSet<PrcDocumentHistory> PrcDocumentHistories { get; set; }

        // BE-PBJ-003: master Pengadaan.
        public DbSet<MstProcurementType> MstProcurementTypes { get; set; }
        public DbSet<MstProcurementItemCategory> MstProcurementItemCategories { get; set; }
        public DbSet<MstProcurementFundSource> MstProcurementFundSources { get; set; }
        public DbSet<MstProcurementItem> MstProcurementItems { get; set; }

        // BE-PBJ-004: lampiran dokumen Pengadaan.
        public DbSet<PrcAttachment> PrcAttachments { get; set; }

        // BE-PBJ-006: permintaan pengadaan (PR) beserta barisnya.
        public DbSet<PrcPurchaseRequest> PrcPurchaseRequests { get; set; }
        public DbSet<PrcPurchaseRequestLine> PrcPurchaseRequestLines { get; set; }

        // BE-PBJ-009: rencana kebutuhan tahunan berversi.
        public DbSet<PrcNeedPlan> PrcNeedPlans { get; set; }
        public DbSet<PrcNeedPlanLine> PrcNeedPlanLines { get; set; }

        // BE-PBJ-010: pagu berversi dan komitmen pagu.
        public DbSet<PrcBudget> PrcBudgets { get; set; }
        public DbSet<PrcBudgetCommitment> PrcBudgetCommitments { get; set; }

        // BE-PBJ-011: rencana paket hasil konsolidasi.
        public DbSet<PrcPackagePlan> PrcPackagePlans { get; set; }
        public DbSet<PrcPackagePlanLine> PrcPackagePlanLines { get; set; }

        // BE-PBJ-VD-001: manajemen vendor — master konfigurasi vendor.
        public DbSet<MstProcurementVendorDocumentType> MstProcurementVendorDocumentTypes { get; set; }
        public DbSet<MstProcurementCategoryDocumentRequirement> MstProcurementCategoryDocumentRequirements { get; set; }
        public DbSet<MstProcurementEvaluationCriterion> MstProcurementEvaluationCriteria { get; set; }

        // BE-PBJ-VD-001: manajemen vendor — profil, kategori, dokumen, usulan status, penilaian.
        public DbSet<PrcVendorProfile> PrcVendorProfiles { get; set; }
        public DbSet<PrcVendorCategory> PrcVendorCategories { get; set; }
        public DbSet<PrcVendorDocument> PrcVendorDocuments { get; set; }
        public DbSet<PrcVendorStatusRequest> PrcVendorStatusRequests { get; set; }
        public DbSet<PrcVendorEvaluation> PrcVendorEvaluations { get; set; }
        public DbSet<PrcVendorEvaluationScore> PrcVendorEvaluationScores { get; set; }

        // BE-PBJ-PS-001: pemilihan penyedia — master metode pengadaan dan dokumen paket.
        public DbSet<MstProcurementMethod> MstProcurementMethods { get; set; }
        public DbSet<MstProcurementPackageDocumentType> MstProcurementPackageDocumentTypes { get; set; }
        public DbSet<MstProcurementPackageDocumentRequirement> MstProcurementPackageDocumentRequirements { get; set; }

        // BE-PBJ-KP-001: kontrak dan pelaksanaan — master aturan SPK/Kontrak.
        public DbSet<MstProcurementContractTypeRule> MstProcurementContractTypeRules { get; set; }

        // BE-PBJ-KP-003: kontrak dan pelaksanaan — kontrak, tahap, termin, addendum, kendala, pemeriksaan, BAST, NCR.
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContract> PrcContracts { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractUnit> PrcContractUnits { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractItem> PrcContractItems { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractStage> PrcContractStages { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractStageItem> PrcContractStageItems { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractScheduleChange> PrcContractScheduleChanges { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractTerm> PrcContractTerms { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractAddendum> PrcContractAddenda { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractAddendumItem> PrcContractAddendumItems { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcContractIssue> PrcContractIssues { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcInspection> PrcInspections { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcInspectionItem> PrcInspectionItems { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcBast> PrcBasts { get; set; }
        public DbSet<QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models.PrcNonConformance> PrcNonConformances { get; set; }

        // BE-PBJ-PS-004: pemilihan penyedia — paket, RFQ, penawaran, evaluasi teknis, negosiasi, penetapan.
        public DbSet<PrcPackage> PrcPackages { get; set; }
        public DbSet<PrcPackageItem> PrcPackageItems { get; set; }
        public DbSet<PrcPackageItemSource> PrcPackageItemSources { get; set; }
        public DbSet<PrcPackageChecklistItem> PrcPackageChecklistItems { get; set; }
        public DbSet<PrcPackageEvaluator> PrcPackageEvaluators { get; set; }
        public DbSet<PrcRfq> PrcRfqs { get; set; }
        public DbSet<PrcRfqInvitation> PrcRfqInvitations { get; set; }
        public DbSet<PrcQuotation> PrcQuotations { get; set; }
        public DbSet<PrcQuotationLine> PrcQuotationLines { get; set; }
        public DbSet<PrcTechnicalCriterion> PrcTechnicalCriteria { get; set; }
        public DbSet<PrcTechnicalEvaluationResult> PrcTechnicalEvaluationResults { get; set; }
        public DbSet<PrcNegotiation> PrcNegotiations { get; set; }
        public DbSet<PrcNegotiationLine> PrcNegotiationLines { get; set; }
        public DbSet<PrcPackageAward> PrcPackageAwards { get; set; }
        #endregion REHABILITATION MANAGEMENT

        #region MEDICAL CHECKUP MANAGEMENT
        // MCU-BP-001, BE-MCU-002. 21 tabel Mcu* milik modul Medical Check-Up (registry Mcu / ACTIVE,
        // MCU-GOV-001). Katalog, jadwal, order, hasil, resume, dan penyerahan; kunjungan, tagihan,
        // serta pesanan Lab/Rad tetap milik modul pemiliknya.
        public DbSet<McuPackage> McuPackages { get; set; }
        public DbSet<McuPackageComponent> McuPackageComponents { get; set; }
        public DbSet<McuPackageComponentRequirement> McuPackageComponentRequirements { get; set; }
        public DbSet<McuPackageCompanyPrice> McuPackageCompanyPrices { get; set; }
        public DbSet<McuExaminationType> McuExaminationTypes { get; set; }
        public DbSet<McuExaminationField> McuExaminationFields { get; set; }
        public DbSet<McuFitnessCategory> McuFitnessCategories { get; set; }
        public DbSet<McuDailySchedule> McuDailySchedules { get; set; }
        public DbSet<McuQuotaOverride> McuQuotaOverrides { get; set; }
        public DbSet<McuOrder> McuOrders { get; set; }
        public DbSet<McuOrderComponent> McuOrderComponents { get; set; }
        public DbSet<McuOrderRequirementCheck> McuOrderRequirementChecks { get; set; }
        public DbSet<McuOrderStatusHistory> McuOrderStatusHistories { get; set; }
        public DbSet<McuOrderDoctorAssignment> McuOrderDoctorAssignments { get; set; }
        public DbSet<McuBookingImport> McuBookingImports { get; set; }
        public DbSet<McuExaminationResult> McuExaminationResults { get; set; }
        public DbSet<McuExaminationResultValue> McuExaminationResultValues { get; set; }
        public DbSet<McuExaminationResultValueRevision> McuExaminationResultValueRevisions { get; set; }
        public DbSet<McuResume> McuResumes { get; set; }
        public DbSet<McuReleaseConsent> McuReleaseConsents { get; set; }
        public DbSet<McuResultDelivery> McuResultDeliveries { get; set; }
        #endregion MEDICAL CHECKUP MANAGEMENT

        #region MEDICAL FEE MANAGEMENT
        // MF-BP-001, BE-MDF-002, BE-MDF-005, BE-MDF-007, BE-MDF-018, BE-MDF-014. Modul Medical Fee (registry Mdf / ACTIVE).
        public DbSet<MstMedicalFeeRole> MstMedicalFeeRoles { get; set; }
        public DbSet<MdfSharingAgreement> MdfSharingAgreements { get; set; }
        public DbSet<MdfSharingRule> MdfSharingRules { get; set; }
        public DbSet<MdfFeePeriod> MdfFeePeriods { get; set; }
        public DbSet<MdfServiceFee> MdfServiceFees { get; set; }
        public DbSet<MdfServiceFeeDetail> MdfServiceFeeDetails { get; set; }
        public DbSet<MdfServiceFeeAdjustment> MdfServiceFeeAdjustments { get; set; }
        public DbSet<MdfUnresolvedService> MdfUnresolvedServices { get; set; }
        public DbSet<MdfFinanceHandoff> MdfFinanceHandoffs { get; set; }
        // Review (ACC) dokter atas draf hasil jasa dan sanggahan (dimensi status terpisah dari status perhitungan).
        public DbSet<MdfDoctorReviewSetting> MdfDoctorReviewSettings { get; set; }
        public DbSet<MdfServiceFeeReview> MdfServiceFeeReviews { get; set; }
        public DbSet<MdfServiceFeeReviewEvent> MdfServiceFeeReviewEvents { get; set; }
        public DbSet<MdfServiceFeeDispute> MdfServiceFeeDisputes { get; set; }
        #endregion MEDICAL FEE MANAGEMENT

        #region NURSE VIEW MANAGEMENT
        public DbSet<NvwDisplayDevice> NvwDisplayDevices { get; set; }
        public DbSet<NvwVitalSignInterval> NvwVitalSignIntervals { get; set; }
        public DbSet<NvwBedTablet> NvwBedTablets { get; set; }
        public DbSet<NvwPatientCall> NvwPatientCalls { get; set; }
        public DbSet<NvwPatientCallEvent> NvwPatientCallEvents { get; set; }
        public DbSet<NvwPatientCallWaitThreshold> NvwPatientCallWaitThresholds { get; set; }
        #endregion NURSE VIEW MANAGEMENT

        #region OPTICAL MANAGEMENT
        // OPT-BP-001, BE-OPT-002. 12 tabel Opt* milik modul Optik (registry Opt / ACTIVE 2026-11-03).
        // Pemeriksaan refraksi, resep, pesanan, keluhan garansi, profil barang, dan pengaturan; kunjungan,
        // stok, tagihan, dan barang tetap milik Registrasi, Farmasi, Billing, dan Master Data.
        public DbSet<OptRefractionExam> OptRefractionExams { get; set; }
        public DbSet<OptRefractionExamRevision> OptRefractionExamRevisions { get; set; }
        public DbSet<OptPrescription> OptPrescriptions { get; set; }
        public DbSet<OptPrescriptionVersion> OptPrescriptionVersions { get; set; }
        public DbSet<OptOrder> OptOrders { get; set; }
        public DbSet<OptOrderItem> OptOrderItems { get; set; }
        public DbSet<OptOrderCancellation> OptOrderCancellations { get; set; }
        public DbSet<OptOrderStatusHistory> OptOrderStatusHistories { get; set; }
        public DbSet<OptWarrantyClaim> OptWarrantyClaims { get; set; }
        public DbSet<OptItemProfile> OptItemProfiles { get; set; }
        public DbSet<OptSetting> OptSettings { get; set; }
        public DbSet<OptSettingRevision> OptSettingRevisions { get; set; }
        #endregion OPTICAL MANAGEMENT

        #endregion HEALTH SERVICE

        #region PLATFORM
        // Pencacah deret nomor bisnis bersama. Dipakai lintas modul lewat NumberSeriesAllocator,
        // tidak pernah disunting lewat layar mana pun (INV-PLT-001, INV-PLT-002).
        public DbSet<NumNumberSeries> NumNumberSeries { get; set; }
        #endregion PLATFORM

        private void StampEpisodeVersions()
        {
            ChangeTracker.DetectChanges();
            if (ChangeTracker.Entries().Any(x => (x.Entity is InpBedLifecycleEvent || x.Entity is InpBedOperationReceipt) &&
                (x.State == EntityState.Modified || x.State == EntityState.Deleted)))
                throw new InvalidOperationException("Lifecycle event dan operation receipt bersifat append-only.");
            // INV-DNH-06: riwayat High/Low Dependency tidak pernah ditimpa maupun dihapus (BE-RWI-234).
            if (ChangeTracker.Entries<InpCareDependencyHistory>().Any(x => x.State == EntityState.Modified || x.State == EntityState.Deleted))
                throw new InvalidOperationException("Riwayat High/Low Dependency bersifat append-only.");
            // Catatan run impor denah tidak diubah setelah dibuat (BE-RWI-237, kamus data 22.2.3).
            if (ChangeTracker.Entries<MstFloorPlanImportRun>().Any(x => x.State == EntityState.Modified || x.State == EntityState.Deleted))
                throw new InvalidOperationException("Catatan run impor denah bersifat append-only.");
            if (ChangeTracker.Entries<AstAssetHistory>().Any(x => x.State == EntityState.Modified || x.State == EntityState.Deleted))
                throw new InvalidOperationException("Linimasa aset bersifat append-only.");
            foreach (var entry in ChangeTracker.Entries<InpEpisode>().Where(x => x.State == EntityState.Modified))
                entry.Entity.Version = entry.Property(x => x.Version).OriginalValue + 1;
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            StampEpisodeVersions();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            StampEpisodeVersions();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
