using System.Web.Mvc;

namespace StoreAdmin.Web.Controllers
{
    public class CustomersController : Controller
    {
        // GET /Customers/Credit/C-000042
        public ActionResult Credit(string id)
        {
            var position = Connections.CustomerCredit().Get(id);
            if (position == null)
            {
                return HttpNotFound();
            }
            return View(position);
        }
    }
}
