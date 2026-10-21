# account-system

# sign up prompt
username_create = input("make a username: ")
password_create = input("make a password: ")
print("account created")

# login prompt
username_ask = input("enter your username: ")
password_ask = input("enter your password: ")

# if-and-else statements
if username_ask == username_create and password_ask == password_create:
    print("welcome to your account")
else:
    print("rejected")