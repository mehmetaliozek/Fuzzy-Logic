from core import Director
import socket
import json

class TcpServer:
    def __init__(self, host='127.0.0.1', port=65432):
        self.host = host
        self.port = port
        self.server_socket = None
        self.director = Director()

    def start(self):
        self.server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.server_socket.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        
        try:
            self.server_socket.bind((self.host, self.port))
            self.server_socket.listen()
            print(f"TcpServer başlatıldı: {self.host}:{self.port}")
            self._accept_clients()
        except Exception as e:
            print(f"Sunucu hatası: {e}")
        finally:
            self.stop()

    def _accept_clients(self):
        while True:
            print("İstemci bekleniyor...")
            conn, addr = self.server_socket.accept()
            with conn:
                print(f"Bağlantı kabul edildi: {addr}")
                self._handle_client(conn)
            print(f"Bağlantı koptu: {addr}")

    def _handle_client(self, conn):
        while True:
            try:
                data = conn.recv(1024)
                if not data: 
                    break
                message = data.decode('utf-8')
                try:
                    inputs = json.loads(message)      
                    decision = self.director.calculate_fuzzy_decision(**inputs)
                    response = json.dumps(decision)
                    conn.sendall(response.encode('utf-8'))                    
                except json.JSONDecodeError:
                    print("Hatali JSON verisi")
            except ConnectionResetError:
                break
            except Exception as e:
                print(f"Hata: {e}")
                break

    def stop(self):
        if self.server_socket:
            self.server_socket.close()