using System.Linq;
using System.ServiceModel;
using System.Web.Mvc;
using StoreAdmin.Data;
using StoreAdmin.Web.ErpOrderService;
using StoreAdmin.Web.Models;

namespace StoreAdmin.Web.Controllers
{
    public class OrdersController : Controller
    {
        // GET /Orders?status=PLACED  — storefront orders, newest first.
        public ActionResult Index(string status)
        {
            ViewBag.Status = status;
            return View(Connections.CommerceOrders().Recent(string.IsNullOrEmpty(status) ? null : status, 200));
        }

        // GET /Orders/Details/100077
        public ActionResult Details(string id)
        {
            var orders = Connections.CommerceOrders();
            var order = orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            ViewBag.Lines = orders.Lines(order.Id);
            return View(order);
        }

        // GET /Orders/Phone
        public ActionResult Phone()
        {
            return View(new PhoneOrderForm { Lines = { new PhoneOrderLine() } });
        }

        // POST /Orders/Phone  — goes into the ERP through the same SOAP interface partners use.
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Phone(PhoneOrderForm form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            var credit = Connections.CustomerCredit().Get(form.CustomerNo);
            if (credit == null)
            {
                ModelState.AddModelError("CustomerNo", "No such customer in the ERP.");
                return View(form);
            }
            switch (CreditDecision.For(credit, form.EstimatedTotal))
            {
                case CreditVerdict.Refuse:
                    ModelState.AddModelError("", "The credit team has refused this account. Take payment by card instead.");
                    return View(form);
                case CreditVerdict.NeedsManager when !form.ManagerApproved:
                    ModelState.AddModelError("ManagerApproved", "This order is over the customer's available credit; a manager must approve it.");
                    return View(form);
            }

            var submission = new OrderSubmission
            {
                CustomerNo = form.CustomerNo,
                ShipTo = new PostalAddress
                {
                    Name = form.ShipToName,
                    Street = new[] { form.Street },
                    City = form.City,
                    Region = form.Region,
                    PostalCode = form.PostalCode,
                    Country = form.Country,
                },
                Line = form.Lines.Select(l => new OrderLine { Sku = l.Sku, Quantity = l.Quantity.ToString() }).ToArray(),
            };

            var client = new OrderServicePortTypeClient("OrderServicePort");
            try
            {
                var result = client.SubmitOrder(submission);
                client.Close();
                TempData["Message"] = "ERP order " + result.OrderNumber + " taken, " + result.TotalAmount.ToString("C") + ".";
                return RedirectToAction("Phone");
            }
            catch (FaultException fault)
            {
                client.Abort();
                ModelState.AddModelError("", "The ERP refused the order: " + fault.Message);
                return View(form);
            }
            catch (CommunicationException)
            {
                client.Abort();
                ModelState.AddModelError("", "The ERP order service did not answer. Try again in a minute.");
                return View(form);
            }
        }
    }
}
