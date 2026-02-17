// Animate elements on scroll
function animateOnScroll() {
    const elements = document.querySelectorAll(
        ".about-img, .about-text, .service-card, .project-item, .contact-form"
    );

    elements.forEach((element) => {
        const elementPosition = element.getBoundingClientRect().top;
        const screenPosition = window.innerHeight / 1.3;

        if (elementPosition < screenPosition) {
            element.style.opacity = "1";
            element.style.transform = "translateY(0)";
        }
    });
}

// Set initial state for animated elements
document
    .querySelectorAll(
        ".about-img, .about-text, .service-card, .project-item, .contact-form"
    )
    .forEach((element) => {
        element.style.opacity = "0";
        element.style.transform = "translateY(50px)";
        element.style.transition = "all 0.5s ease";
    });

window.addEventListener("scroll", animateOnScroll);
window.addEventListener("load", animateOnScroll);

// Chatbot functionality
const chatbotContainer = document.getElementById("chatbot-container");
const chatIcon = document.getElementById("chatbot-icon");
const chatbotClose = document.getElementById("chatbot-close");
const chatInput = document.getElementById("chat-input");
const chatSendButton = document.getElementById("chat-send");
const chatMessages = document.getElementById("chat-messages");
let quickReplies = document.querySelectorAll(".quick-reply");

// Toggle chatbot visibility
chatIcon.addEventListener("click", () => {
    chatbotContainer.classList.toggle("active");
});

// Close chatbot
chatbotClose.addEventListener("click", () => {
    chatbotContainer.classList.remove("active");
});

// Send message function
function sendMessage() {
    const message = chatInput.value.trim();
    if (message) {
        addMessage(message, "user");
        chatInput.value = "";

        // Bot response after a short delay
        setTimeout(() => {
            botResponse(message);
        }, 1000);
    }
}

// Send message on button click
chatSendButton.addEventListener("click", sendMessage);

// Send message on Enter key
chatInput.addEventListener("keypress", (e) => {
    if (e.key === "Enter") {
        sendMessage();
    }
});

// Quick reply buttons
function setupQuickReplies() {
    quickReplies.forEach((button) => {
        button.addEventListener("click", () => {
            const reply = button.getAttribute("data-reply");
            addMessage(button.textContent, "user");

            // Bot response after a short delay
            setTimeout(() => {
                handleQuickReply(reply);
            }, 1000);
        });
    });
}

// Initialize quick replies
setupQuickReplies();

// Add message to chat
function addMessage(text, sender) {
    const messageElement = document.createElement("div");
    messageElement.classList.add("message", `${sender}-message`);
    messageElement.textContent = text;
    chatMessages.appendChild(messageElement);
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

// Bot response logic
function botResponse(userMessage) {
    userMessage = userMessage.toLowerCase();
    let botMessage = "";

    if (
        userMessage.includes("service") ||
        userMessage.includes("what do you do")
    ) {
        botMessage =
            "We offer a wide range of security solutions including CCTV installation, maintenance, smart surveillance systems, and remote monitoring. Which service are you interested in?";
    } else if (
        userMessage.includes("product") ||
        userMessage.includes("portfolio")
    ) {
        botMessage =
            "Our CCTV and security system installations have served homes, offices, and commercial spaces. Check out our range of products in the Products section on our website.";
    } else if (
        userMessage.includes("contact") ||
        userMessage.includes("phone") ||
        userMessage.includes("email")
    ) {
        botMessage =
            "You can reach us at:\n📞 Phone:01-5313660\n✉️ Email: unitechnep@gmail.com\n📍 Address: Newroad-22 ,kathmandu Nepal";
    } else if (
        userMessage.includes("quote") ||
        userMessage.includes("price") ||
        userMessage.includes("cost")
    ) {
        botMessage =
            "To get an accurate quote for your CCTV or security system project, please fill out the contact form on our website or call us directly. We’ll need a few details about your specific requirements to provide the best estimate for you.";
    } else if (
        userMessage.includes("hello") ||
        userMessage.includes("hlo") ||
        userMessage.includes("hi") ||
        userMessage.includes("hey")
    ) {
        botMessage =
            "Hello! How can I assist you with your CCTV or security needs today?";
    } else {
        botMessage =
            "I'm sorry, I didn’t understand that. Could you please rephrase? Or you can ask me about our CCTV services, products, or contact information.";
    }

    addMessage(botMessage, "bot");

    // Add quick replies after bot message
    if (
        !userMessage.includes("hello") &&
        !userMessage.includes("hlo") &&
        !userMessage.includes("hi") &&
        !userMessage.includes("hey")
    ) {
        setTimeout(() => {
            const quickReplyElement = document.createElement("div");
            quickReplyElement.classList.add("message", "bot-message");
            quickReplyElement.innerHTML = `
                        Is there anything else I can help you with?
                        <div class="quick-replies">
                            <button class="quick-reply" data-reply="services">Our Services</button>
                            <button class="quick-reply" data-reply="products">View Products</button>
                            <button class="quick-reply" data-reply="contact">Contact Info</button>
                            <button class="quick-reply" data-reply="quote">Get a Quote</button>
                        </div>
                    `;
            chatMessages.appendChild(quickReplyElement);
            chatMessages.scrollTop = chatMessages.scrollHeight;

            // Update quick replies and reattach event listeners
            quickReplies = document.querySelectorAll(".quick-reply");
            setupQuickReplies();
        }, 300);
    }
}

// Handle quick replies
function handleQuickReply(replyType) {
    let botMessage = "";

    switch (replyType) {
        case "services":
            botMessage =
                "We offer a wide range of CCTV and security services including:\n\n📹 CCTV Installation\n🏢 Commercial Security Systems\n🔧 Maintenance & Upgrades\n\nWhich service are you most interested in?";
            break;
        case "products":
            botMessage =
                "We have completed numerous CCTV and security products, from residential setups to commercial installations. You can view our featured products in the 'Products' section of our website. Is there a specific type of product you’d like to see?";
            break;
        case "contact":
            botMessage =
                "You can reach us through these channels:\n\n📞 Phone:01-5313660\n✉️ Email: unitechnep@gmail.com\n📍 Address: Newroad-22,KTM ,Nepal \n\nOur working hours are Sunday-Friday, 9:00 AM - 6:00 PM.";
            break;
        case "quote":
            botMessage =
                "To get an accurate quote for your CCTV or security project, we’ll need to know:\n\n• Type of installation (home, office, commercial)\n• Number of cameras or devices\n• Your preferred timeline\n• Your budget\n\nPlease fill out the contact form on our website or call us for a detailed estimate.";
            break;
    }

    addMessage(botMessage, "bot");

    // Add follow-up quick replies
    setTimeout(() => {
        const quickReplyElement = document.createElement("div");
        quickReplyElement.classList.add("message", "bot-message");
        quickReplyElement.innerHTML = `
        Can I help you with anything else?
        <div class="quick-replies">
            <button class="quick-reply" data-reply="services">Our Services</button>
            <button class="quick-reply" data-reply="products">View Products</button>
            <button class="quick-reply" data-reply="contact">Contact Info</button>
            <button class="quick-reply" data-reply="quote">Get a Quote</button>
        </div>
        `;
        chatMessages.appendChild(quickReplyElement);
        chatMessages.scrollTop = chatMessages.scrollHeight;

        // Update quick replies and reattach event listeners
        quickReplies = document.querySelectorAll(".quick-reply");
        setupQuickReplies();
    }, 300);
}
