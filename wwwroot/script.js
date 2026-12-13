async function login(){
    const username=document.getElementById("login_username");
    const password=document.getElementById("login_password");

    try{
        const res=await fetch("/api/login/",{
            method:"POST",
            headers:{"Content-Type":"application/json"},
            body:JSON.stringify({
                username:username.value.trim(),
                password:password.value.trim()
            })
        });
        if(res.status===401)
            return alert("Wrong username or password.");
        if(!res.ok)
            throw new Error("HTTP "+res.status);
        alert("Logged in!");
        document.getElementById("username").textContent=username.value.trim();
        document.getElementById("password").textContent=password.value.trim(); //debugging
        username.value="";
        password.value="";
    }
    catch(err){
        alert("Error: "+err.message);
    }
}

async function register() {
    const username=document.getElementById("registration_username");
    const email=document.getElementById("registration_email");
    const password=document.getElementById("registration_password");
    const password_confirmation=document.getElementById("registration_password_confirmation");
    const name=document.getElementById("registration_name");

    if(password.value.trim()!==password_confirmation.value.trim()){
        return alert("Passwords don't match.");
    }

    try{
        const res=await fetch("/api/register/",{
            method:"POST",
            headers:{"Content-Type":"application/json"},
            body:JSON.stringify({
                username:username.value.trim(),
                password:password.value.trim()
            })
        })
        if(res.status===400)
            return alert("Please provide an username and a password.");
        if(res.status===409)
            return alert("Username already taken.");
        if(!res.ok)
            throw new Error("HTTP: "+res.status);
        alert("Account created.");
    }
    catch(err){
        return alert("Error: "+err.message);
    }
}

async function deleteUser(){
    username=document.getElementById("username");
    password=document.getElementById("password");
    if(username==="")
        return alert("You are not logged in.");
    var res=await fetch("/api/delete", {
        method:"POST",
        headers: {"Content-Type": "application/json"},
        body:JSON.stringify({
            username:username.textContent,
            password:password.textContent
        })
    });
    if(!res.ok)
        return alert("Wrong username or password.");
    username.value="";
    return alert("Account deleted.");
}