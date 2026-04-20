using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class ChargeItemTh
{
    public string ItemCode { get; set; } = null!;

    public string? ItemDescription { get; set; }

    public string? ChargeType { get; set; }

    public string? ChargeUnit { get; set; }

    public string? ConsolItemCode { get; set; }

    public string? CostAccCode { get; set; }

    public decimal? CostAmt { get; set; }

    public string? CostAnalysisCode { get; set; }

    public string? CostCenterCode { get; set; }

    public decimal? CostPercent { get; set; }

    public string? CostVatCode { get; set; }

    public string? CurrCode { get; set; }

    public string? DepartmentCode { get; set; }

    public string? ItemShortCode { get; set; }

    public string? JobType { get; set; }

    public string? LocalName { get; set; }

    public string? LockVatFlag { get; set; }

    public string? ProvisionAccCode { get; set; }

    public string? RecoverableFlag { get; set; }

    public string? Remark { get; set; }

    public string? SalesAccCode { get; set; }

    public string? SalesAnalysisCode { get; set; }

    public string? SalesCostFlag { get; set; }

    public string? SalesProvisionAccCode { get; set; }

    public string? SiteCode { get; set; }

    public string? SplitByMethod { get; set; }

    public string? UomCode { get; set; }

    public string? VatCode { get; set; }

    public string? WholdTaxCode { get; set; }

    public string? WholdTaxDescription { get; set; }

    public string StatusCode { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDateTime { get; set; }

    public string UpdateBy { get; set; } = null!;

    public DateTime UpdateDateTime { get; set; }

    public string? AttachmentFlag { get; set; }
}
