import subprocess
import os
import sys

def call_engine(params):
    # Fixed path to the C# project
    project_path = "../Engine_CSharp/Engine_CSharp.csproj"
    cmd = ["dotnet", "run", "--project", project_path, "--"] + params
    try:
        result = subprocess.run(cmd, capture_output=True, text=True)
        return result.stdout.strip()
    except Exception as e:
        return f"PYTHON_ERROR: {str(e)}"

def print_table(data_rows):
    if not data_rows or data_rows[0] == "":
        print("\nEmpty set (0.00 sec)")
        return
    header = f"| {'ID':<5} | {'LAST NAME':<12} | {'FIRST NAME':<12} | {'BIRTHDATE':<12} | {'AGE':<3} | {'STATUS':<15} |"
    sep = "-" * len(header)
    print(f"\n{sep}\n{header}\n{sep}")
    for row in data_rows:
        if "|" in row:
            c = row.split('|')
            print(f"| {c[0]:<5} | {c[1]:<12} | {c[2]:<12} | {c[3]:<12} | {c[4]:<3} | {c[5]:<15} |")
    print(f"{sep}\n")

print("Welcome to SaaDB Monitor. Type 'USE SAAD_DB' to start.")

while True:
    main_cmd = input("SaaDB [(none)]> ").strip().upper()
    if main_cmd == "EXIT": break
    if main_cmd == "USE SAAD_DB":
        print("Database changed to 'SAAD_DB'.")
        while True:
            query = input("SaaDB [SAAD_DB]> ").strip().lower()
            if query == "exit": exit()
            elif query == "describe":
                res = call_engine(["LIST"])
                print_table(res.split('\n'))
            elif query == "insert":
                uid = input("ID: ")
                ln = input("Last Name: ")
                fn = input("First Name: ")
                dob = input("Birthdate (DD-MM-YYYY): ")
                st = input("Employment Status: ")
                res = call_engine(["INSERT", uid, ln, fn, dob, st])
                print(f"Result: {res}")
            elif query == "delete":
                target = input("Enter ID to delete: ")
                res = call_engine(["DELETE", target])
                print(f"Result: {res}")
            elif query == "update":
                target = input("Enter ID to modify: ")
                print(f"--- Editing Record {target} ---")
                ln = input("Last Name: "); fn = input("First Name: ")
                dob = input("Birthdate (DD-MM-YYYY): "); st = input("Employment Status: ")
                res = call_engine(["UPDATE", target, ln, fn, dob, st])
                print(f"Result: {res}")