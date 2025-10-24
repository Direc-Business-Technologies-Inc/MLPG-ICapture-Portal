using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirecLayer
{
    public class PostingStringBuilderHelpers
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public QueryHelper query = new QueryHelper();
        public static string PostBySalesOrder(MobileViewModel.MarketingDocumentViewModel arr,
            List<MobileViewModel.MarketingDocumentRowViewModel> arr2, string Price, string CardCode, string TenantName,
            int PaymentGroup, string Remarks, string DocDueDate)
        {
            StringBuilder json = new StringBuilder();
            int LineNum = 0;
            //foreach (var items2 in arr)
            //{
            //var duedate =  Convert.ToDateTime(arr.ScannedDate);

            json.AppendLine("{");
            //json.AppendLine($@"""CardCode"" : ""{model.CommendEmployeeID}"", ");
            json.AppendLine($@"""CardCode"" : ""{arr.CardCode}"", ");
            json.AppendLine($@"""DocDueDate"" : ""{DocDueDate}"", ");            
            json.AppendLine($@"""Address"" : """", ");
            json.AppendLine($@"""U_ICAP"" : ""Y"", ");
            json.AppendLine($@"""Comments"" : ""{arr.Remarks}"", ");
            json.AppendLine($@"""U_Remarks"" : ""Posted via ICAPTURE Web Portal last {DateTime.Now}"", ");
            json.AppendLine($@"""DocumentLines"" : ");
            json.AppendLine("[");
            foreach (var item in arr2)
            {

                json.AppendLine("{");
                json.AppendLine($@"""LineNum"" : ""{LineNum}"", ");
                json.AppendLine($@"""ItemCode"" : ""{item.ItemCode}"", ");
                json.AppendLine($@"""Quantity"" : ""{item.Quantity}"", ");
                json.AppendLine($@"""Price"" : ""{item.Price}"", ");
                json.AppendLine($@"""WarehouseCode"" : ""{item.WarehouseCode}"", ");
                json.AppendLine($@"""CostingCode"" : ""{item.OcrCode}"", ");
                json.AppendLine($@"""ProjectCode"" : ""{item.Project}"", ");
                //json.AppendLine($@"""VatGroup"" : ""{item.}"", ");
                json.AppendLine($@"""U_Serial"" : ""{item.U_Serial}"", ");
                json.AppendLine($@"""LineTotal"" : ""{item.LineTotal}"", ");
                json.AppendLine($@"""UoMEntry"" : ""{item.UomEntry}"", ");
                json.AppendLine($@"""UoMCode"" : ""{item.Uom}"", ");
                json.AppendLine($@"""U_Present"" : ""{item.U_Present}"", ");
                json.AppendLine($@"""U_Previous"" : ""{item.U_Previous}"", ");
                json.AppendLine($@"""U_Meter"" : ""{item.Meter}"", ");
                json.AppendLine($@"""U_PressureType"" : ""{item.U_PressureType}"", ");
                json.AppendLine($@"""U_WhsName"" : ""{item.WarehouseName}"", ");
                json.AppendLine($@"""U_Consumption"" : ""{item.U_Consumption}"", ");
                json.AppendLine($@"""U_BillingUoM"" : ""{item.U_BillingUoM}"", ");
                json.AppendLine($@"""U_ScannedDate"" : ""{item.ScannedDate}"", ");
                json.AppendLine($@"""U_Method"" : ""{item.Method}"", ");
                json.AppendLine($@"""U_CustomerGroup"" : ""{item.U_CustomerGroup}"", ");
                json.AppendLine($@"""U_AssignedTechnician"" : ""{item.AssignedTechnician}"", ");
                json.AppendLine($@"""U_API_Vendor"" : ""{item.Tenant}"", ");
                json.AppendLine($@"""U_ICAP"" : ""{item.U_ICAP}"", ");
                json.AppendLine($@"""U_RefNo"" : ""{item.RefNo}"", ");

                #region 2022_09_12_CHANGE_REQUEST
                json.AppendLine($@"""U_Technician"" : ""{item.U_Technician}"", ");
                json.AppendLine($@"""U_TenantRep"" : ""{item.U_TenantRepresentative}"", ");
                json.AppendLine($@"""U_SiteStatus"" : ""{item.U_SiteStatus}"", ");
                #endregion

                json.AppendLine($@"""SerialNum"" : ""{item.Serial}"", ");
                json.AppendLine($@"""CostingCode2"" : ""{item.OcrCode2}"", ");
                json.AppendLine($@"""COGSCostingCode2"" : ""{item.OcrCode2}"", ");
                json.AppendLine("},");
                LineNum++;
            }
            json.AppendLine("]");
            json.AppendLine("}");
            // }
            return json.ToString();
        }


    }
}
