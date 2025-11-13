# Final Task

## Task Description
**Launch URL:** [https://www.saucedemo.com/](https://www.saucedemo.com/)

---

## UC-1: Test Login Form with Empty Credentials
1. Type any credentials into **Username** and **Password** fields.  
2. Clear the inputs.  
3. Hit the **Login** button.  
4. Check the error message: **"Username is required"**.

---

## UC-2: Test Login Form with Credentials by Passing Username
1. Type any credentials in **Username**.  
2. Enter **Password**.  
3. Clear the **Password** input.  
4. Hit the **Login** button.  
5. Check the error message: **"Password is required"**.

---

## UC-3: Test Login Form with Valid Username & Password
1. Type credentials in **Username** (use values under *Accepted usernames* section).  
2. Enter **Password** as `secret_sauce`.  
3. Click **Login**.  
4. Validate the page title **"Swag Labs"** in the dashboard.

---

## Additional Requirements
Provide:
- **Parallel execution**
- **Logging for tests**
- **Data Provider** to parametrize tests  

Ensure all tasks (UC-1, UC-2, UC-3) support these conditions.

---

## Tools and Technologies

| Category | Tools / Options |
|-----------|----------------|
| **Test Automation Tool** | Selenium WebDriver |
| **Browsers** | 1. Firefox<br>2. Edge |
| **Locators** | CSS |
| **Test Runner** | MSTest |
| **Assertions** | FluentAssertions |
| **[Optional] Design Patterns** | 1. Singleton<br>2. Adapter<br>3. Strategy |
| **[Optional] Approach** | BDD |
| **[Optional] Logger** | Serilog |
