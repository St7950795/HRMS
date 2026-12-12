using System;

namespace HRMS_Main.Model
{
    public class MasterEarningTypeModel
    {
        public int EarntypeId { get; set; }
        public string EarningName { get; set; }
    }

    public class MasterEarningRuleModel
    {
        public int EarningsId { get; set; }
        public int EarntypeId { get; set; }
        public string EarningName { get; set; }
        public decimal EarningsPercentage { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class MasterDeductionTypeModel
    {
        public int DeductionTypeId { get; set; }
        public string DeductionsName { get; set; }
    }

    public class MasterDeductionRuleModel
    {
        public int DeductionId { get; set; }
        public int DeductionTypeId { get; set; }
        public string DeductionsName { get; set; }
        public decimal DeductionPercentage { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class PayrollDeptItemModel
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
    }

    public class PayrollDesigItemModel
    {
        public int DesignationId { get; set; }
        public string Name { get; set; }
    }
}