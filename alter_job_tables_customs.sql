-- Add customs02_date, customs04_date, latest_customs_status to all job tables

ALTER TABLE job_th ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_hk ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_gz ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_my ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_nb ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_sg ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_sh ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_sz ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;
ALTER TABLE job_ph ADD customs02_date DATETIME NULL, customs04_date DATETIME NULL, latest_customs_status NVARCHAR(50) NULL;