async function login(){
    const username=document.getElementById("login_username").value.trim();
    const password=document.getElementById("login_password").value.trim();

    try{
        const res=await fetch("/api/login/",{
            method:"POST",
            headers:{"Content-Type":"application/json"},
            body:JSON.stringify({
                username:username,
                password:password
            })
        });
        if(res.status===409)
            return alert("Username already taken L bozo");
        if(!res.ok)
            throw new Error("HTTP "+res.status);
        alert("Account created");
    }
    catch(err){
        alert("Error idk "+err.message);
    }
    
}