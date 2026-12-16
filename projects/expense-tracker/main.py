"""A simple local expense tracker using Python's standard library."""
from datetime import date
import sqlite3

DB_NAME = "expenses.db"


def connect():
    db = sqlite3.connect(DB_NAME)
    db.execute("""
        CREATE TABLE IF NOT EXISTS expenses (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            amount REAL NOT NULL CHECK(amount > 0),
            category TEXT NOT NULL,
            spent_on TEXT NOT NULL,
            note TEXT DEFAULT ''
        )
    """)
    return db


def add_expense(db):
    try:
        amount = float(input("Amount: ").strip())
        if amount <= 0:
            raise ValueError
    except ValueError:
        print("Enter an amount greater than zero.")
        return

    category = input("Category: ").strip().title()
    if not category:
        print("Category cannot be empty.")
        return
    spent_on = input(f"Date [{date.today().isoformat()}]: ").strip()
    spent_on = spent_on or date.today().isoformat()
    note = input("Note (optional): ").strip()

    try:
        date.fromisoformat(spent_on)
        db.execute(
            "INSERT INTO expenses(amount, category, spent_on, note) VALUES (?, ?, ?, ?)",
            (amount, category, spent_on, note),
        )
        db.commit()
        print("Expense saved.")
    except ValueError:
        print("Use a valid date in YYYY-MM-DD format.")


def show_expenses(db):
    rows = db.execute(
        "SELECT id, spent_on, category, amount, note FROM expenses ORDER BY spent_on DESC, id DESC LIMIT 30"
    ).fetchall()
    if not rows:
        print("No expenses recorded yet.")
        return
    print("\nID  DATE        CATEGORY             AMOUNT     NOTE")
    print("-" * 66)
    for item_id, spent_on, category, amount, note in rows:
        print(f"{item_id:<3} {spent_on:<11} {category[:20]:<20} {amount:>8.2f}   {note}")


def show_summary(db):
    total = db.execute("SELECT COALESCE(SUM(amount), 0) FROM expenses").fetchone()[0]
    print(f"\nTotal spending: {total:.2f}")
    rows = db.execute(
        "SELECT category, SUM(amount) FROM expenses GROUP BY category ORDER BY SUM(amount) DESC"
    ).fetchall()
    for category, amount in rows:
        print(f"  {category:<20} {amount:>10.2f}")


def main():
    with connect() as db:
        while True:
            print("\n=== EXPENSE TRACKER ===")
            print("1. Add expense\n2. View recent expenses\n3. Spending summary\n4. Exit")
            choice = input("Choose an option: ").strip()
            if choice == "1":
                add_expense(db)
            elif choice == "2":
                show_expenses(db)
            elif choice == "3":
                show_summary(db)
            elif choice == "4":
                print("Goodbye!")
                break
            else:
                print("Please choose 1, 2, 3, or 4.")


if __name__ == "__main__":
    main()
