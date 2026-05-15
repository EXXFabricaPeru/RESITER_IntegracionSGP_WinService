using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Serialization;


// 
// Este código fuente fue generado automáticamente por wsdl, Versión=4.6.1055.0.
// 


/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("wsdl", "4.6.1055.0")]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Web.Services.WebServiceBindingAttribute(Name="ServiceSoap", Namespace="http://tempuri.org/")]
public partial class Service : System.Web.Services.Protocols.SoapHttpClientProtocol {
    
    private System.Threading.SendOrPostCallback DocumentInputOperationCompleted;
    
    /// <remarks/>
    public Service(string _url) {
        this.Url = _url;
    }
    
    /// <remarks/>
    public event DocumentInputCompletedEventHandler DocumentInputCompleted;
    
    /// <remarks/>
    [System.Web.Services.Protocols.SoapDocumentMethodAttribute("http://tempuri.org/DocumentInput", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Wrapped)]
    public string DocumentInput(
                string ReceiverCode, 
                string SenderCode, 
                string Number, 
                string DocumentTypeCode, 
                string Date, 
                string ReceivedDate, 
                string DueDate, 
                decimal NetAmount, 
                decimal TaxAmount, 
                decimal FreeAmount, 
                decimal DiscountAmount, 
                decimal OtherTaxesAmount, 
                decimal TotalAmount, 
                string BranchCode, 
                string ReferenceNumber, 
                string ReferenceCode, 
                string Xml, 
                string PDFbase64, 
                short FlowCode, 
                string Comments,
                string SourceData) {
        object[] results = this.Invoke("DocumentInput", new object[] {
                    ReceiverCode,
                    SenderCode,
                    Number,
                    DocumentTypeCode,
                    Date,
                    ReceivedDate,
                    DueDate,
                    NetAmount,
                    TaxAmount,
                    FreeAmount,
                    DiscountAmount,
                    OtherTaxesAmount,
                    TotalAmount,
                    BranchCode,
                    ReferenceNumber,
                    ReferenceCode,
                    Xml,
                    PDFbase64,
                    FlowCode,
                    Comments,
                    SourceData});
        return ((string)(results[0]));
    }
    
    /// <remarks/>
    public System.IAsyncResult BeginDocumentInput(
                string ReceiverCode, 
                string SenderCode, 
                string Number, 
                string DocumentTypeCode, 
                string Date, 
                string ReceivedDate, 
                string DueDate, 
                decimal NetAmount, 
                decimal TaxAmount, 
                decimal FreeAmount, 
                decimal DiscountAmount, 
                decimal OtherTaxesAmount, 
                decimal TotalAmount, 
                string BranchCode, 
                string ReferenceNumber, 
                string ReferenceCode, 
                string Xml, 
                string PDFbase64, 
                short FlowCode, 
                string Comments, 
                string SourceData,
                System.AsyncCallback callback, 
                object asyncState) {
        return this.BeginInvoke("DocumentInput", new object[] {
                    ReceiverCode,
                    SenderCode,
                    Number,
                    DocumentTypeCode,
                    Date,
                    ReceivedDate,
                    DueDate,
                    NetAmount,
                    TaxAmount,
                    FreeAmount,
                    DiscountAmount,
                    OtherTaxesAmount,
                    TotalAmount,
                    BranchCode,
                    ReferenceNumber,
                    ReferenceCode,
                    Xml,
                    PDFbase64,
                    FlowCode,
                    Comments,
                    SourceData}, callback, asyncState);
    }
    
    /// <remarks/>
    public string EndDocumentInput(System.IAsyncResult asyncResult) {
        object[] results = this.EndInvoke(asyncResult);
        return ((string)(results[0]));
    }
    
    /// <remarks/>
    public void DocumentInputAsync(
                string ReceiverCode, 
                string SenderCode, 
                string Number, 
                string DocumentTypeCode, 
                string Date, 
                string ReceivedDate, 
                string DueDate, 
                decimal NetAmount, 
                decimal TaxAmount, 
                decimal FreeAmount, 
                decimal DiscountAmount, 
                decimal OtherTaxesAmount, 
                decimal TotalAmount, 
                string BranchCode, 
                string ReferenceNumber, 
                string ReferenceCode, 
                string Xml, 
                string PDFbase64, 
                short FlowCode, 
                string Comments,
                string SourceData) {
        this.DocumentInputAsync(ReceiverCode, SenderCode, Number, DocumentTypeCode, Date, ReceivedDate, DueDate, NetAmount, TaxAmount, FreeAmount, DiscountAmount, OtherTaxesAmount, TotalAmount, BranchCode, ReferenceNumber, ReferenceCode, Xml, PDFbase64, FlowCode, Comments, SourceData, null);
    }
    
    /// <remarks/>
    public void DocumentInputAsync(
                string ReceiverCode, 
                string SenderCode, 
                string Number, 
                string DocumentTypeCode, 
                string Date, 
                string ReceivedDate, 
                string DueDate, 
                decimal NetAmount, 
                decimal TaxAmount, 
                decimal FreeAmount, 
                decimal DiscountAmount, 
                decimal OtherTaxesAmount, 
                decimal TotalAmount, 
                string BranchCode, 
                string ReferenceNumber, 
                string ReferenceCode, 
                string Xml, 
                string PDFbase64, 
                short FlowCode, 
                string Comments,
                string SourceData, 
                object userState) {
        if ((this.DocumentInputOperationCompleted == null)) {
            this.DocumentInputOperationCompleted = new System.Threading.SendOrPostCallback(this.OnDocumentInputOperationCompleted);
        }
        this.InvokeAsync("DocumentInput", new object[] {
                    ReceiverCode,
                    SenderCode,
                    Number,
                    DocumentTypeCode,
                    Date,
                    ReceivedDate,
                    DueDate,
                    NetAmount,
                    TaxAmount,
                    FreeAmount,
                    DiscountAmount,
                    OtherTaxesAmount,
                    TotalAmount,
                    BranchCode,
                    ReferenceNumber,
                    ReferenceCode,
                    Xml,
                    PDFbase64,
                    FlowCode,
                    Comments,
                    SourceData}, this.DocumentInputOperationCompleted, userState);
    }
    
    private void OnDocumentInputOperationCompleted(object arg) {
        if ((this.DocumentInputCompleted != null)) {
            System.Web.Services.Protocols.InvokeCompletedEventArgs invokeArgs = ((System.Web.Services.Protocols.InvokeCompletedEventArgs)(arg));
            this.DocumentInputCompleted(this, new DocumentInputCompletedEventArgs(invokeArgs.Results, invokeArgs.Error, invokeArgs.Cancelled, invokeArgs.UserState));
        }
    }
    
    /// <remarks/>
    public new void CancelAsync(object userState) {
        base.CancelAsync(userState);
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("wsdl", "4.6.1055.0")]
public delegate void DocumentInputCompletedEventHandler(object sender, DocumentInputCompletedEventArgs e);

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("wsdl", "4.6.1055.0")]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DocumentInputCompletedEventArgs : System.ComponentModel.AsyncCompletedEventArgs {
    
    private object[] results;
    
    internal DocumentInputCompletedEventArgs(object[] results, System.Exception exception, bool cancelled, object userState) : 
            base(exception, cancelled, userState) {
        this.results = results;
    }
    
    /// <remarks/>
    public string Result {
        get {
            this.RaiseExceptionIfNecessary();
            return ((string)(this.results[0]));
        }
    }
}
