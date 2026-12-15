"""Order Taking System — Python 3 / SQLite."""
import sqlite3
from pathlib import Path
from datetime import datetime

DB=Path(__file__).with_name("orders.db")
TAX=.05
STATUSES=("Received","Preparing","Ready","Completed","Cancelled")

def connect():
    c=sqlite3.connect(DB); c.row_factory=sqlite3.Row; return c

def initialize():
    with connect() as c:
        c.executescript("""
        CREATE TABLE IF NOT EXISTS orders(id INTEGER PRIMARY KEY, customer TEXT NOT NULL, created_at TEXT, status TEXT DEFAULT 'Received');
        CREATE TABLE IF NOT EXISTS items(id INTEGER PRIMARY KEY, order_id INTEGER REFERENCES orders(id), name TEXT NOT NULL, quantity INTEGER CHECK(quantity>0), price REAL CHECK(price>=0));
        """)

def take_order():
    customer=input("Customer name: ").strip()
    if not customer: print("Customer is required."); return
    with connect() as c:
        oid=c.execute("INSERT INTO orders(customer,created_at) VALUES(?,?)",(customer,datetime.now().isoformat())).lastrowid
    print(f"Order {oid}: enter item name blank to finish.")
    while True:
        name=input("Item: ").strip()
        if not name: break
        try:
            qty=int(input("Quantity: ")); price=float(input("Unit price: "))
            if qty<=0 or price<0: raise ValueError
        except ValueError: print("Invalid quantity or price."); continue
        with connect() as c: c.execute("INSERT INTO items(order_id,name,quantity,price) VALUES(?,?,?,?)",(oid,name,qty,price))
    receipt(oid)

def queue():
    with connect() as c: rows=c.execute("SELECT * FROM orders ORDER BY id DESC").fetchall()
    print("\nORDER QUEUE")
    for r in rows: print(f"#{r['id']} | {r['customer']} | {r['status']} | {r['created_at']}")
    if not rows: print("No orders yet.")

def update_status():
    queue()
    try: oid=int(input("Order ID: "))
    except ValueError: print("Invalid ID."); return
    print(" / ".join(STATUSES)); status=input("New status: ").strip().title()
    if status not in STATUSES: print("Unknown status."); return
    with connect() as c:
        cur=c.execute("UPDATE orders SET status=? WHERE id=?",(status,oid))
        print("Updated." if cur.rowcount else "Order not found.")

def receipt(oid):
    with connect() as c:
        order=c.execute("SELECT * FROM orders WHERE id=?",(oid,)).fetchone()
        items=c.execute("SELECT * FROM items WHERE order_id=?",(oid,)).fetchall()
    if not order: print("Order not found."); return
    sub=sum(i["quantity"]*i["price"] for i in items)
    print(f"\nRECEIPT #{oid} — {order['customer']} — {order['status']}")
    for i in items: print(f"{i['name']} x{i['quantity']} = {i['quantity']*i['price']:.2f}")
    print(f"Subtotal {sub:.2f} | Tax {sub*TAX:.2f} | Total {sub*(1+TAX):.2f}")

def main():
    initialize()
    while True:
        print("\nORDER TAKING — 1 New order | 2 Queue | 3 Update status | 4 Receipt | 0 Exit")
        choice=input("Select: ").strip()
        if choice=="0": break
        elif choice=="1": take_order()
        elif choice=="2": queue()
        elif choice=="3": update_status()
        elif choice=="4":
            try: receipt(int(input("Order ID: ")))
            except ValueError: print("Invalid ID.")
        else: print("Invalid selection.")

if __name__=="__main__": main()
