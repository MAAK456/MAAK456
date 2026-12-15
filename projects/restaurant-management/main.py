"""Restaurant Management System — Python 3 / SQLite."""
import sqlite3
from pathlib import Path
from datetime import datetime

DB = Path(__file__).with_name("restaurant.db")
TAX = 0.05

def connect():
    c = sqlite3.connect(DB)
    c.row_factory = sqlite3.Row
    c.execute("PRAGMA foreign_keys=ON")
    return c

def initialize():
    with connect() as c:
        c.executescript("""
        CREATE TABLE IF NOT EXISTS menu(id INTEGER PRIMARY KEY, name TEXT UNIQUE NOT NULL, price REAL NOT NULL CHECK(price>=0), available INTEGER DEFAULT 1);
        CREATE TABLE IF NOT EXISTS dining_tables(id INTEGER PRIMARY KEY, seats INTEGER NOT NULL, status TEXT DEFAULT 'Available');
        CREATE TABLE IF NOT EXISTS orders(id INTEGER PRIMARY KEY, table_id INTEGER REFERENCES dining_tables(id), created_at TEXT, status TEXT DEFAULT 'Open');
        CREATE TABLE IF NOT EXISTS order_items(id INTEGER PRIMARY KEY, order_id INTEGER REFERENCES orders(id), menu_id INTEGER REFERENCES menu(id), quantity INTEGER CHECK(quantity>0), unit_price REAL);
        """)
        if c.execute("SELECT COUNT(*) FROM menu").fetchone()[0] == 0:
            c.executemany("INSERT INTO menu(name,price) VALUES(?,?)", [("Burger",8.5),("Pizza",10),("Pasta",9.25),("Lemonade",2.5)])
        if c.execute("SELECT COUNT(*) FROM dining_tables").fetchone()[0] == 0:
            c.executemany("INSERT INTO dining_tables(id,seats) VALUES(?,?)", [(1,2),(2,2),(3,4),(4,4),(5,6)])

def menu():
    with connect() as c: rows=c.execute("SELECT * FROM menu WHERE available=1").fetchall()
    print("\nMENU")
    for r in rows: print(f"{r['id']}: {r['name']} — {r['price']:.2f}")

def tables():
    with connect() as c: rows=c.execute("SELECT * FROM dining_tables").fetchall()
    for r in rows: print(f"Table {r['id']} ({r['seats']} seats): {r['status']}")

def new_order():
    tables()
    try: tid=int(input("Table number: "))
    except ValueError: print("Invalid table."); return
    with connect() as c:
        t=c.execute("SELECT * FROM dining_tables WHERE id=?", (tid,)).fetchone()
        if not t or t["status"]!="Available": print("Table unavailable."); return
        oid=c.execute("INSERT INTO orders(table_id,created_at) VALUES(?,?)", (tid,datetime.now().isoformat())).lastrowid
        c.execute("UPDATE dining_tables SET status='Occupied' WHERE id=?", (tid,))
    print(f"Order {oid} opened. Enter 0 to finish.")
    while True:
        menu()
        try:
            mid=int(input("Menu item ID: "))
            if mid==0: break
            qty=int(input("Quantity: "))
            if qty<=0: raise ValueError
        except ValueError: print("Enter valid positive numbers."); continue
        with connect() as c:
            item=c.execute("SELECT * FROM menu WHERE id=? AND available=1",(mid,)).fetchone()
            if not item: print("Item unavailable."); continue
            c.execute("INSERT INTO order_items(order_id,menu_id,quantity,unit_price) VALUES(?,?,?,?)",(oid,mid,qty,item["price"]))
    bill(oid)

def bill(oid):
    with connect() as c:
        order=c.execute("SELECT * FROM orders WHERE id=?",(oid,)).fetchone()
        items=c.execute("SELECT m.name,i.quantity,i.unit_price FROM order_items i JOIN menu m ON m.id=i.menu_id WHERE i.order_id=?",(oid,)).fetchall()
    if not order: print("Order not found."); return
    sub=sum(i["quantity"]*i["unit_price"] for i in items)
    print(f"\nBILL #{oid}")
    for i in items: print(f"{i['name']} x{i['quantity']} = {i['quantity']*i['unit_price']:.2f}")
    print(f"Subtotal: {sub:.2f} | Tax: {sub*TAX:.2f} | Total: {sub*(1+TAX):.2f}")

def close_order():
    try: oid=int(input("Order ID: "))
    except ValueError: print("Invalid ID."); return
    with connect() as c:
        order=c.execute("SELECT table_id FROM orders WHERE id=? AND status='Open'",(oid,)).fetchone()
        if not order: print("Open order not found."); return
        c.execute("UPDATE orders SET status='Closed' WHERE id=?",(oid,))
        c.execute("UPDATE dining_tables SET status='Available' WHERE id=?",(order["table_id"],))
    print("Order closed; table available.")

def main():
    initialize()
    while True:
        print("\nRESTAURANT MANAGEMENT — 1 Menu | 2 Tables | 3 New order | 4 Close order | 0 Exit")
        choice=input("Select: ").strip()
        if choice=="0": break
        elif choice=="1": menu()
        elif choice=="2": tables()
        elif choice=="3": new_order()
        elif choice=="4": close_order()
        else: print("Invalid selection.")

if __name__=="__main__": main()
