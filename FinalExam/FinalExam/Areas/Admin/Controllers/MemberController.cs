using FinalExam.Areas.Admin.ViewModels.Members;
using FinalExam.DAL;
using FinalExam.Models;
using FinalExam.Utilities.Enums;
using FinalExam.Utilities.Extentions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Moderator")]
    public class MemberController : Controller
    { 
        private readonly IWebHostEnvironment _env;


        private readonly AppDbContext _context;

        public MemberController(AppDbContext context, IWebHostEnvironment env = null)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Member> members = await _context.Members.ToListAsync();
            return View(members);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (vm.Image == null)
            {
                return NotFound();
            }
            

            if (vm.Image.ValidatorType("images/"))
            {
                ModelState.AddModelError("Photo", "Upload the correct image type -image");
                return View(vm);

            }
            if (vm.Image.ValidatorSize(FileSize.MB, 8))
            {
                ModelState.AddModelError("Photo", "The image size should less than 8 Mb  ");
                return View(vm);
            }
            Member member = new Member
            {

                FullName = vm.FullName,
                Description = vm.Description,
                Position = vm.Position,
                Image = await vm.Image.CreateFile(_env.WebRootPath, "images"),

            };

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));




        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id<0)
            {
                return NotFound();
            }

            var member = await _context.Members.FindAsync(id);

            if (member == null) return NotFound();

            UpdateMemberVM vM = new UpdateMemberVM()
            {
                FullName = member.FullName,
                Description = member.Description,
                Position= member.Position,
            };


            return View(vM);
        }


        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateMemberVM vM)
        {

            if (id==null || id<0 )
            {
                return BadRequest();

            }
            var dbmember = await _context.Members.FindAsync(id);

            if (dbmember == null) return NotFound();

            if (vM.Image != null)
            {
                if (vM.Image.ValidatorType("images/"))
                {
                    ModelState.AddModelError("Photo", "The image type is not suitable");
                    return View(vM);

                }
                if (vM.Image.ValidatorSize(FileSize.MB, 8))
                {
                    ModelState.AddModelError("Photo", "Size is not correct");
                    return View(vM);
                }
                if (dbmember.Image != null)
                {
                    dbmember.Image.DeleteFile(_env.WebRootPath, "images");
                }
                dbmember.Image = await vM.Image.CreateFile(_env.WebRootPath, "images");
            }

            dbmember.FullName = vM.FullName;
            dbmember.Description = vM.Description;
            dbmember.Position = vM.Position;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));


        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id<0)
                return NotFound();

            var dbmember = await _context.Members.FindAsync(id);

            if (dbmember == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(dbmember.Image))
            {
                dbmember.Image.DeleteFile(_env.WebRootPath, "images");
            }

            _context.Members.Remove(dbmember);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Detail(int? id)
        {
            if(id == null || id < 0)
            {
                return NotFound();
            }

            Member? member = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);


            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }


    }
}
