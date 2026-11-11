use Northwind
GO

SELECT
    p.product_id,
    p.product_name,
    p.reorder_level
FROM products p
WHERE p.units_in_stock>0

SELECT
    s.company_name,
    s.city,
    s.phone
FROM suppliers s

SELECT
    e.first_name,
    e.last_name,
    e.title,
    e.hire_date
FROM employees e

SELECT
    p.product_id,
    p.product_name,
    p.units_in_stock
FROM products p
ORDER BY units_in_stock DESC;

SELECT
    c.company_name,
    c.country
FROM customers c
ORDER BY country,company_name ASC

SELECT
    p.product_id,
    p.product_name,
    p.unit_price
FROM products p
WHERE unit_price BETWEEN 15 AND 40;

SELECT 
    c.company_name,
    c.contact_name,
    c.country
FROM customers c
WHERE c.country NOT IN ('UK','USA')

SELECT
    p.product_id,
    p.product_name
FROM products p
WHERE p.product_name LIKE '%Cheese'

SELECT
    c.customer_id,
    c.company_name,
    c.city
FROM customers c
WHERE c.city IS NOT NULL

SELECT DISTINCT
 c.city
FROM customers c

SELECT
    p.product_name,
    p.unit_price,
    p.reorder_level,
    p.unit_price - p.reorder_level AS price_diff
FROM products p

SELECT
    p.product_id,
    p.product_name,
    p.units_in_stock,
    p.units_in_stock + 25 AS new_stock
FROM products p
WHERE p.units_in_stock = 0;

SELECT
    p.product_name,
    c.category_name
FROM products p JOIN categories c
ON p.category_id = c.category_id
WHERE c.category_name = 'Beverages'

SELECT 
     c.company_name,
    e.first_name,
    e.last_name,
    o.order_date
FROM orders o 
JOIN customers c 
ON o.customer_id = c.customer_id
JOIN employees e
ON o.employee_id = e.employee_id

SELECT 
    s.company_name,
    p.product_name
FROM suppliers s
JOIN products p
ON s.supplier_id = p.supplier_id

SELECT 
    e.employee_id,
    e.first_name,
    e.last_name,
    COUNT(o.order_id) AS order_count
FROM employees e
LEFT JOIN orders o
ON e.employee_id = o.employee_id
GROUP BY     
    e.employee_id,
    e.first_name,
    e.last_name;

SELECT
    city,
    COUNT(customer_id) AS customer_count
FROM customers
GROUP BY city;

SELECT
    c.category_id,
    c.category_name,
    COUNT(p.product_id) AS product_count
FROM categories c
JOIN products p
ON c.category_id = p.category_id
GROUP BY 
    c.category_id,
    c.category_name
HAVING COUNT(p.product_id) > 3

SELECT
    s.supplier_id,
    s.company_name,
    MIN(p.unit_price) AS min_price,
    MAX(p.unit_price) AS max_price
FROM
suppliers s
LEFT JOIN products p
ON s.supplier_id = p.supplier_id
GROUP BY
    s.supplier_id,
    s.company_name;

SELECT 
    c.customer_id,
    c.company_name,
    COUNT(o.order_id) AS order_count
FROM customers c
JOIN orders o
ON c.customer_id = o.customer_id
GROUP BY
    c.customer_id,
    c.company_name
HAVING COUNT(o.order_id) > 10;

SELECT 
    o.ship_country,
    AVG(o.freight) AS average_freight
FROM orders o
GROUP BY o.ship_country

SELECT
    order_id,
    COUNT(DISTINCT product_id) AS product_count
FROM order_details
GROUP BY order_id;

SELECT
    YEAR(order_date) AS order_year,
    COUNT(order_id) AS order_count
FROM orders
GROUP BY YEAR(order_date)
ORDER BY order_year;

SELECT
    c.category_name,
    SUM(p.units_in_stock) AS total_stock
FROM categories c
INNER JOIN products p
    ON c.category_id = p.category_id
GROUP BY c.category_name;

SELECT
    p.product_id,
    p.product_name,
    SUM(
        od.unit_price * od.quantity * od.discount
    ) AS total_discount
FROM order_details od
INNER JOIN products p
    ON od.product_id = p.product_id
WHERE od.discount > 0
GROUP BY
    p.product_id,
    p.product_name;

SELECT 
    p.product_id,
    p.product_name,
    p.unit_price,
    p.category_id
FROM products p
WHERE p.unit_price >
(
    SELECT
        AVG(p2.unit_price)
    FROM products p2
    WHERE p2.category_id = p.category_id
);

SELECT
    c.category_id,
    c.category_name
FROM categories c
WHERE NOT EXISTS
(
    SELECT 1
    FROM products p
    WHERE p.category_id = c.category_id
);

SELECT
    p.product_id,
    p.product_name
FROM products p
WHERE NOT EXISTS
(
    SELECT 1
    FROM order_details od
    WHERE od.product_id = p.product_id
);

SELECT TOP 3
    product_id,
    product_name,
    units_in_stock
FROM products
ORDER BY units_in_stock ASC;

SELECT
    order_id,
    customer_id,
    order_date,
    shipped_date,
    ship_country
FROM orders o
WHERE o.order_date >= '1996-07-01'
AND o.order_date < '1997-01-01'
AND o.ship_country = 'Germany'

SELECT
    e.first_name,
    e.last_name,
    m.title AS manager_title
FROM employees e
LEFT JOIN employees m
    ON e.reports_to = m.employee_id;

SELECT
    c.category_name,
    p.product_name,
    c.description
FROM categories c
JOIN products p
ON c.category_id = p.category_id

SELECT
    s.shipper_id,
    s.company_name,
    COUNT(o.order_id) AS order_count
FROM shippers s
LEFT JOIN orders o
ON s.shipper_id = o.ship_via
GROUP BY  
    s.shipper_id,
    s.company_name;

SELECT
    c.company_name,
    c.contact_name,
    c.city
FROM customers c
WHERE c.city = 'London'
ORDER BY c.company_name DESC

SELECT
    product_id,
    product_name,
    units_in_stock,
    reorder_level
FROM products p
WHERE p.units_in_stock < 20
OR p.reorder_level > 10

SELECT
    c.customer_id,
    c.company_name,
    MIN(o.order_date) AS first_order_date,
    MAX(o.order_date) AS last_order_date
FROM customers c
LEFT JOIN orders o
ON c.customer_id = o.customer_id
GROUP BY 
   c.customer_id,
    c.company_name;

SELECT
    p.product_id,
    p.product_name,
    SUM(od.quantity) AS total_quantity
FROM products p
INNER JOIN order_details od
    ON p.product_id = od.product_id
GROUP BY
    p.product_id,
    p.product_name
HAVING SUM(od.quantity) > 100;

SELECT
    product_id,
    product_name,
    discontinued
FROM products
WHERE product_name LIKE 'A%'
AND discontinued = 0;

SELECT
    order_id,
    COUNT(DISTINCT product_id) AS product_count,
    SUM(quantity) AS total_quantity
FROM order_details
GROUP BY order_id
ORDER BY order_id;