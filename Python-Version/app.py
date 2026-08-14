import tkinter as tk
from tkinter import ttk, messagebox
import threading
import time

from validators import is_valid_domain, is_valid_zone_id, is_valid_api_token, is_valid_url
from cloudflare_api import purge_cache
from cache_checker import check_cache_status
from curl_generator import generate_sanitized_curl_preview, generate_curl_command

class CloudflareCachePurgeApp(tk.Tk):
    def __init__(self):
        super().__init__()
        
        self.title("Cloudflare Cache Purge")
        self.geometry("500x750")
        self.configure(bg="#ffffff")
        self.resizable(False, False)
        
        # Configure styles
        self.style = ttk.Style(self)
        self.style.theme_use("clam")
        
        self.style.configure("TFrame", background="#ffffff")
        self.style.configure("TLabel", background="#ffffff", font=("Segoe UI", 10))
        self.style.configure("Header.TLabel", background="#ffffff", font=("Segoe UI", 14, "bold"))
        self.style.configure("Status.TLabel", background="#f8f9fa", font=("Consolas", 9), padding=10)
        self.style.configure("TButton", font=("Segoe UI", 10), padding=5)
        
        self._create_widgets()
        self._layout_widgets()

    def _create_widgets(self):
        self.main_frame = ttk.Frame(self, padding="20 20 20 20")
        
        # Cloudflare Configuration
        self.lbl_config_header = ttk.Label(self.main_frame, text="Cloudflare Configuration", style="Header.TLabel")
        
        self.lbl_domain = ttk.Label(self.main_frame, text="Domain (e.g. example.com):")
        self.var_domain = tk.StringVar()
        self.ent_domain = ttk.Entry(self.main_frame, textvariable=self.var_domain, width=50)
        
        self.lbl_zone_id = ttk.Label(self.main_frame, text="Zone ID:")
        self.var_zone_id = tk.StringVar()
        self.ent_zone_id = ttk.Entry(self.main_frame, textvariable=self.var_zone_id, width=50)
        
        self.lbl_api_token = ttk.Label(self.main_frame, text="API Token:")
        self.var_api_token = tk.StringVar()
        self.ent_api_token = ttk.Entry(self.main_frame, textvariable=self.var_api_token, width=50, show="*")
        
        self.var_show_token = tk.BooleanVar(value=False)
        self.chk_show_token = tk.Checkbutton(
            self.main_frame, 
            text="Show Token", 
            variable=self.var_show_token,
            command=self._toggle_token_visibility,
            bg="#ffffff",
            font=("Segoe UI", 9)
        )
        
        # Cache Resource
        self.lbl_resource_header = ttk.Label(self.main_frame, text="Cache Resource", style="Header.TLabel")
        
        self.lbl_url = ttk.Label(self.main_frame, text="URL to Purge:")
        self.var_url = tk.StringVar()
        self.ent_url = ttk.Entry(self.main_frame, textvariable=self.var_url, width=50)
        
        # Action Buttons
        self.btn_frame = ttk.Frame(self.main_frame)
        self.btn_check_cache = ttk.Button(self.btn_frame, text="Check Cache", command=self._on_check_cache)
        self.btn_purge_cache = ttk.Button(self.btn_frame, text="Purge Cache", command=self._on_purge_cache)
        self.btn_copy_curl = ttk.Button(self.btn_frame, text="Copy cURL", command=self._on_copy_curl)
        self.btn_clear = ttk.Button(self.btn_frame, text="Clear", command=self._on_clear)
        
        # Output Area
        self.lbl_output_header = ttk.Label(self.main_frame, text="Status & Results", style="Header.TLabel")
        
        self.txt_output = tk.Text(self.main_frame, height=18, width=55, font=("Consolas", 9), bg="#f8f9fa", relief="solid", borderwidth=1)
        self.txt_output.config(state=tk.DISABLED)

    def _layout_widgets(self):
        self.main_frame.pack(fill=tk.BOTH, expand=True)
        
        # Config Section
        self.lbl_config_header.grid(row=0, column=0, sticky=tk.W, pady=(0, 10))
        
        self.lbl_domain.grid(row=1, column=0, sticky=tk.W, pady=(0, 2))
        self.ent_domain.grid(row=2, column=0, sticky=tk.EW, pady=(0, 10))
        
        self.lbl_zone_id.grid(row=3, column=0, sticky=tk.W, pady=(0, 2))
        self.ent_zone_id.grid(row=4, column=0, sticky=tk.EW, pady=(0, 10))
        
        self.lbl_api_token.grid(row=5, column=0, sticky=tk.W, pady=(0, 2))
        self.ent_api_token.grid(row=6, column=0, sticky=tk.EW, pady=(0, 5))
        self.chk_show_token.grid(row=7, column=0, sticky=tk.W, pady=(0, 15))
        
        # Resource Section
        self.lbl_resource_header.grid(row=8, column=0, sticky=tk.W, pady=(10, 10))
        self.lbl_url.grid(row=9, column=0, sticky=tk.W, pady=(0, 2))
        self.ent_url.grid(row=10, column=0, sticky=tk.EW, pady=(0, 20))
        
        # Buttons
        self.btn_frame.grid(row=11, column=0, sticky=tk.EW, pady=(0, 20))
        self.btn_check_cache.pack(side=tk.LEFT, padx=(0, 5))
        self.btn_purge_cache.pack(side=tk.LEFT, padx=(0, 5))
        self.btn_copy_curl.pack(side=tk.LEFT, padx=(0, 5))
        self.btn_clear.pack(side=tk.RIGHT)
        
        # Output Section
        self.lbl_output_header.grid(row=12, column=0, sticky=tk.W, pady=(0, 10))
        self.txt_output.grid(row=13, column=0, sticky=tk.EW)
        
        self.main_frame.columnconfigure(0, weight=1)

    def _toggle_token_visibility(self):
        if self.var_show_token.get():
            self.ent_api_token.config(show="")
        else:
            self.ent_api_token.config(show="*")

    def _log(self, message: str, clear: bool = False):
        self.txt_output.config(state=tk.NORMAL)
        if clear:
            self.txt_output.delete(1.0, tk.END)
        self.txt_output.insert(tk.END, message + "\n")
        self.txt_output.see(tk.END)
        self.txt_output.config(state=tk.DISABLED)

    def _on_clear(self):
        self.var_domain.set("")
        self.var_zone_id.set("")
        self.var_api_token.set("")
        self.var_url.set("")
        self._log("", clear=True)

    def _validate_inputs(self, check_api_token=True) -> bool:
        domain = self.var_domain.get()
        zone_id = self.var_zone_id.get()
        token = self.var_api_token.get()
        url = self.var_url.get()
        
        if not is_valid_domain(domain):
            messagebox.showerror("Validation Error", "Invalid Domain format.")
            return False
            
        if check_api_token:
            if not is_valid_zone_id(zone_id):
                messagebox.showerror("Validation Error", "Invalid Zone ID format (must be 32 hex chars).")
                return False
            if not is_valid_api_token(token):
                messagebox.showerror("Validation Error", "Invalid API Token format.")
                return False
                
        if not is_valid_url(url):
            messagebox.showerror("Validation Error", "Invalid URL format. Must start with http:// or https://")
            return False
            
        return True

    def _disable_buttons(self):
        self.btn_check_cache.config(state=tk.DISABLED)
        self.btn_purge_cache.config(state=tk.DISABLED)
        self.btn_copy_curl.config(state=tk.DISABLED)
        self.btn_clear.config(state=tk.DISABLED)

    def _enable_buttons(self):
        self.btn_check_cache.config(state=tk.NORMAL)
        self.btn_purge_cache.config(state=tk.NORMAL)
        self.btn_copy_curl.config(state=tk.NORMAL)
        self.btn_clear.config(state=tk.NORMAL)

    def _on_check_cache(self):
        if not self._validate_inputs(check_api_token=False):
            return
            
        url = self.var_url.get()
        self._log("CHECKING CACHE...", clear=True)
        self._disable_buttons()
        self.btn_check_cache.config(text="Checking...")
        
        def run_check():
            success, result = check_cache_status(url)
            self.after(0, self._handle_check_cache_result, success, result)
            
        threading.Thread(target=run_check, daemon=True).start()

    def _handle_check_cache_result(self, success, result):
        self.btn_check_cache.config(text="Check Cache")
        self._enable_buttons()
        
        self._log("CACHE STATUS\n", clear=True)
        
        if success:
            self._log(f"HTTP Status:      {result['http_status']}")
            headers = result["headers"]
            if headers:
                for k, v in headers.items():
                    self._log(f"{k:<17} {v}")
            else:
                self._log("No Cloudflare cache headers found in response.")
        else:
            self._log("✗ CHECK FAILED\n")
            if result['http_status']:
                self._log(f"HTTP Status: {result['http_status']}")
            if result['error_message']:
                self._log(f"Error: {result['error_message']}")

    def _on_purge_cache(self):
        if not self._validate_inputs(check_api_token=True):
            return
            
        url = self.var_url.get()
        zone_id = self.var_zone_id.get()
        token = self.var_api_token.get()
        
        confirm = messagebox.askyesno("Confirm Purge", f"Are you sure you want to purge this URL?\n\n{url}")
        if not confirm:
            return
            
        self._log("PURGING...", clear=True)
        self._disable_buttons()
        self.btn_purge_cache.config(text="Purging...")
        
        def run_purge():
            success, result = purge_cache(zone_id, token, url)
            self.after(0, self._handle_purge_result, success, result, url)
            
        threading.Thread(target=run_purge, daemon=True).start()

    def _handle_purge_result(self, success, result, url):
        self.btn_purge_cache.config(text="Purge Cache")
        self._enable_buttons()
        
        if success:
            self._log("✓ PURGE ACCEPTED\n", clear=True)
            self._log(f"HTTP Status: {result['http_status']}")
            self._log("Cloudflare Success: true")
            self._log(f"Purge Request ID: {result['request_id']}\n")
            
            # Post-purge check
            self._log("POST-PURGE CACHE OBSERVATION (waiting 2s...)")
            self._disable_buttons()
            
            def run_post_check():
                time.sleep(2)
                check_success, check_result = check_cache_status(url)
                self.after(0, self._handle_post_check_result, check_success, check_result)
                
            threading.Thread(target=run_post_check, daemon=True).start()
            
        else:
            self._log("✗ PURGE FAILED\n", clear=True)
            if result.get('http_status'):
                self._log(f"HTTP Status: {result['http_status']}\n")
            
            if result.get('retry_after'):
                self._log(f"Retry-After: {result['retry_after']}")
                
            self._log("Cloudflare Error:")
            if result.get('error_code'):
                self._log(f"{result['error_code']}")
            if result.get('error_message'):
                self._log(f"{result['error_message']}")

    def _handle_post_check_result(self, success, result):
        self._enable_buttons()
        self._log("\nPOST-PURGE CACHE OBSERVATION\n")
        
        if success:
            self._log(f"HTTP Status: {result['http_status']}")
            headers = result["headers"]
            if headers:
                for k, v in headers.items():
                    self._log(f"{k}: {v}")
            else:
                self._log("No Cloudflare cache headers found.")
        else:
            self._log("✗ POST-PURGE CHECK FAILED")
            if result.get('error_message'):
                self._log(f"Error: {result['error_message']}")

    def _on_copy_curl(self):
        zone_id = self.var_zone_id.get()
        token = self.var_api_token.get()
        url = self.var_url.get()
        
        if not zone_id or not token or not url:
            messagebox.showwarning("Missing Input", "Please provide Zone ID, API Token, and URL to generate cURL.")
            return
            
        preview = generate_sanitized_curl_preview(zone_id, url)
        self._log("cURL PREVIEW:\n", clear=True)
        self._log(preview)
        self._log("\nWarning:\nThe copied command contains your Cloudflare API token.\nDo not share it publicly.")
        
        real_curl = generate_curl_command(zone_id, token, url)
        self.clipboard_clear()
        self.clipboard_append(real_curl)
        
        messagebox.showinfo("cURL Copied", "The full cURL command (with your real token) has been copied to your clipboard.\n\nKeep it safe!")

if __name__ == "__main__":
    app = CloudflareCachePurgeApp()
    app.mainloop()
