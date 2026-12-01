using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace StoreAdmin.Data
{
    /// <summary>
    /// A row of the storefront's order list, as staff see it. Read-only: the
    /// commerce schema belongs to commerce-db and orders change only through
    /// order-service.
    /// </summary>
    public class CommerceOrderRow
    {
        public long Id { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerRef { get; set; }
        public string Channel { get; set; }
        public string Status { get; set; }
        public int TotalCents { get; set; }
        public DateTime PlacedAt { get; set; }
    }

    public class CommerceOrderLineRow
    {
        public short LineNo { get; set; }
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public int UnitPriceCents { get; set; }
    }

    /// <summary>
    /// Reads the 2023 storefront's orders straight from PostgreSQL through a
    /// read-only login. There is no API for this list; the back-office was given
    /// database access in 2023 as a stopgap and has kept it.
    /// </summary>
    public class CommerceOrders
    {
        private readonly Func<IDbConnection> _connect;

        public CommerceOrders(Func<IDbConnection> connect)
        {
            _connect = connect;
        }

        public IList<CommerceOrderRow> Recent(string status, int limit)
        {
            using (var db = _connect())
            {
                return db.Query<CommerceOrderRow>(@"
                    SELECT id AS Id, order_number AS OrderNumber, customer_ref AS CustomerRef,
                           channel AS Channel, status AS Status, total_cents AS TotalCents,
                           placed_at AS PlacedAt
                      FROM commerce.orders
                     WHERE (@Status IS NULL OR status = @Status)
                     ORDER BY placed_at DESC
                     LIMIT @Limit",
                    new { Status = status, Limit = limit }).ToList();
            }
        }

        public CommerceOrderRow Find(string orderNumber)
        {
            using (var db = _connect())
            {
                return db.QuerySingleOrDefault<CommerceOrderRow>(@"
                    SELECT id AS Id, order_number AS OrderNumber, customer_ref AS CustomerRef,
                           channel AS Channel, status AS Status, total_cents AS TotalCents,
                           placed_at AS PlacedAt
                      FROM commerce.orders
                     WHERE order_number = @OrderNumber",
                    new { OrderNumber = orderNumber });
            }
        }

        public IList<CommerceOrderLineRow> Lines(long orderId)
        {
            using (var db = _connect())
            {
                return db.Query<CommerceOrderLineRow>(@"
                    SELECT l.line_no AS LineNo, l.sku AS Sku, p.name AS ProductName,
                           l.quantity AS Quantity, l.unit_price_cents AS UnitPriceCents
                      FROM commerce.order_lines l
                      JOIN commerce.products p ON p.sku = l.sku
                     WHERE l.order_id = @OrderId
                     ORDER BY l.line_no",
                    new { OrderId = orderId }).ToList();
            }
        }
    }
}
