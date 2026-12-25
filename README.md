# Gym Management System — ASP.NET Core MVC (Session 04 Demo + Trainer CRUD Task)

ASP.NET Core 9.0 MVC application implementing everything from Session 04:
- **Service Layer & Separation of Concerns**: `Controller (HTTP) -> Service (Business Rules & AutoMapper) -> Repository (EF Core) -> DbContext`.
- **Plan Module**: `IPlanService` / `PlanService`, `PlanViewModel`, `UpdatePlanViewModel`, `[ValidateAntiForgeryToken]`, `ToggleStatus` (Activate / Deactivate with active/upcoming membership guard), and Client-Side Validation (`jQuery Validation + Unobtrusive`).
- **Member Module**: `IMemberRepository`, `IMemberService`, `MemberController`, `Member/Index.cshtml`, and `Member/Details.cshtml` with AutoMapper.
- **Session 04 Task — Full Trainer CRUD Module**:
  - `Index`: Table with live search, name, email, phone, and specialty.
  - `Details`: Full profile info, formatted address, specialty, and hire date.
  - `Create`: Specialty & Gender enum dropdowns, Egyptian phone regex validation, unique Email & Phone check.
  - `Edit`: Updates Email, Phone, Address, and Specialty only by mapping onto the existing entity (`_mapper.Map(model, trainer)`).
  - `Delete`: GET confirmation page + POST delete with `[ValidateAntiForgeryToken]`, blocking deletion if the trainer has future sessions.

## How to Run Locally

1. Open `GymManagementSystem.sln` in Visual Studio 2022 (or Rider).
2. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` if needed.
3. Open **Package Manager Console** and run:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
4. Run the project (`F5`) and navigate to `/Plan`, `/Member`, and `/Trainer`.
